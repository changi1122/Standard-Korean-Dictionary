using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.ApplicationModel;
using Windows.Storage;
using 표준국어대사전.Models;

namespace 표준국어대사전.Classes
{
    /// <summary>
    /// 한자 사전 데이터베이스 — Data\hanja_dict.txt를 읽어 한자/독음별로 조회한다.
    ///
    /// 데이터 구조 (전수 검증 결과):
    ///  - 28,608개 항목 / 27,552개 고유 한자. 1,000개 한자가 멀티독음(최대 4독음).
    ///  - 파일은 독음(한글) 순 정렬 — 한자 조회는 코드포인트 인덱스를 직접 구성해야 한다.
    ///  - 구독음/현대독음 이중 등록이 섞여 있으므로 (예: 車 = 거/차, 樂 = 낙/락/악/요)
    ///    독음을 합치거나 중복 제거하지 않고, 한자 코드포인트별 배열로 그대로 그룹화한다.
    ///  - 56개 한자는 U+FFFF 초과 → 키는 char가 아닌 int 코드포인트.
    ///  - 뜻이 빈 항목이 20,081건(70%) → HanjaInfo.HasMeaning으로 분기.
    /// </summary>
    public class HanjaDatabase
    {
        const string DATA_FILE = "Data/hanja_dict.txt";

        //LoadAsync 완료 후 설정되는 단일 인스턴스 — 앱 시작 시 1회 로드해 사용
        public static HanjaDatabase Current { get; private set; }

        //한자 코드포인트 → 독음별 항목 배열 (파일 순서 보존)
        readonly Dictionary<int, HanjaInfo[]> byCodePoint;
        //한글 독음 → 항목 목록 (파일 순서 보존)
        readonly Dictionary<string, HanjaInfo[]> byReading;

        //전체 항목 수 (28,608)
        public int EntryCount { get; private set; }

        //고유 한자 수 (27,552)
        public int HanjaCount
        {
            get { return byCodePoint.Count; }
        }

        HanjaDatabase(List<HanjaInfo> entries)
        {
            EntryCount = entries.Count;
            byCodePoint = entries.GroupBy(e => e.CodePoint)
                                 .ToDictionary(g => g.Key, g => g.ToArray());
            byReading = entries.GroupBy(e => e.Reading)
                               .ToDictionary(g => g.Key, g => g.ToArray());
        }

        /// <summary>
        /// 데이터 파일을 읽어 데이터베이스를 구성한다. 완료 후 Current에 설정된다.
        /// </summary>
        public static async Task<HanjaDatabase> LoadAsync()
        {
            string text = await ReadDataFileAsync();
            List<HanjaInfo> entries = Parse(text);
            Current = new HanjaDatabase(entries);
            return Current;
        }

        //EnsureLoaded용: 로드 진행 여부와 로드 완료 후 호출할 콜백 목록 (UI 스레드에서만 사용)
        static bool isLoading;
        static List<Action> loadCallbacks = new List<Action>();

        /// <summary>
        /// 한자 데이터가 실제로 필요할 때 1회 로드한다 (지연 로딩 싱글톤).
        /// 이미 로드 완료면 onLoaded를 즉시 호출하고, 로드 중이면 완료 후 호출하며,
        /// 최초 호출이면 로드를 시작한다. UI 스레드에서 호출해야 한다.
        /// </summary>
        public static void EnsureLoaded(Action onLoaded)
        {
            if (Current != null)
            {
                if (onLoaded != null) onLoaded();
                return;
            }

            if (onLoaded != null) loadCallbacks.Add(onLoaded);
            if (isLoading) return;

            isLoading = true;
            _ = LoadAndNotifyAsync();   // fire-and-forget: 완료 콜백에서 알림
        }

        //EnsureLoaded로 시작되는 실제 로드 — 실패해도 예외를 전파하지 않고(관측되지 않는 예외 방지)
        //콜백을 호출하며, 다음 시도에 다시 시도할 수 있도록 상태를 되돌린다.
        static async Task LoadAndNotifyAsync()
        {
            try
            {
                await LoadAsync();
            }
            catch (Exception)
            {
                isLoading = false;
            }

            List<Action> callbacks = loadCallbacks;
            loadCallbacks = new List<Action>();
            foreach (Action callback in callbacks)
                callback();
        }

        //한자 문자로 조회 (U+FFFF 초과 한자 포함, 첫 글자만 사용) — 없으면 null
        public HanjaInfo[] GetByHanja(string hanja)
        {
            return GetByCodePoint(HanjaInfo.GetCodePoint(hanja));
        }

        //한자 코드포인트로 조회 — 해당 한자의 모든 독음 항목 (파일 순서), 없으면 null
        public HanjaInfo[] GetByCodePoint(int codePoint)
        {
            HanjaInfo[] result;
            return byCodePoint.TryGetValue(codePoint, out result) ? result : null;
        }

        //한글 독음으로 조회 (예: "낙") — 해당 독음의 모든 한자 항목 (파일 순서), 없으면 null
        public HanjaInfo[] GetByReading(string reading)
        {
            HanjaInfo[] result;
            return byReading.TryGetValue(reading, out result) ? result : null;
        }

        //모든 한자의 항목 배열 (순서 보장 없음)
        public IEnumerable<HanjaInfo[]> AllHanja
        {
            get { return byCodePoint.Values; }
        }

        //패키지 설치 위치에서 데이터 파일을 읽는다.
        //비패키지(개발 실행)로 실행되는 경우 출력 디렉터리의 사본을 사용한다.
        static async Task<string> ReadDataFileAsync()
        {
            string relative = DATA_FILE.Replace('/', Path.DirectorySeparatorChar);
            try
            {
                StorageFile file = await Package.Current.InstalledLocation.GetFileAsync(relative);
                using (Stream stream = await file.OpenStreamForReadAsync())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return await reader.ReadToEndAsync();
                }
            }
            catch (Exception)
            {
                return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, relative), Encoding.UTF8);
            }
        }

        //파일 내용 파싱 — 형식: 독음:한자:뜻:부수:부수외획수:총획수
        //(전 28,608줄이 정확히 6필드임이 검증됨 — 그 외 형식은 건너뛴다)
        static List<HanjaInfo> Parse(string text)
        {
            var entries = new List<HanjaInfo>();
            string[] lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line[0] == '#')
                    continue;   // 빈 줄/주석

                string[] f = line.Split(':');
                if (f.Length != 6)
                    continue;   // 잘못된 줄

                int except, total;
                if (!int.TryParse(f[4], out except) || !int.TryParse(f[5], out total))
                    continue;

                entries.Add(new HanjaInfo
                {
                    Reading = f[0],
                    Hanja = f[1],
                    CodePoint = HanjaInfo.GetCodePoint(f[1]),
                    Meaning = f[2],
                    Radical = f[3],
                    StrokesExceptRadical = except,
                    TotalStrokes = total,
                    LineNumber = i + 1,
                });
            }
            return entries;
        }
    }
}
