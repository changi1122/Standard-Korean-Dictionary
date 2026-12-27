using System;

namespace 표준국어대사전.Models
{
    /// <summary>
    /// 한자 사전 항목 1건 — hanja_dict.txt의 줄 1개에 해당한다.
    /// 파일 형식: 독음:한자:뜻:부수:부수외획수:총획수  (전체 28,608개 항목)
    /// </summary>
    public class HanjaInfo
    {
        //한글 독음 (예: "낙") — 구독음/현대독음 등 같은 한자의 여러 독음이 별개 항목으로 존재
        public string Reading { get; set; }
        //한자 문자 1글자 — U+FFFF를 초과하는 한자 56개가 포함되므로 char가 아닌 string으로 보관
        //(해당 한자는 C# 문자열에서 surrogate pair 2글자로 표현됨)
        public string Hanja { get; set; }
        //한자의 유니코드 코드포인트 — 한자 단위 그룹화/조회의 키 (surrogate pair 안전)
        public int CodePoint { get; set; }
        //뜻(훈) — 전체의 약 70%(20,081건)가 빈 문자열 (희귀·이체 한자)
        public string Meaning { get; set; }
        //부수 (예: "水")
        public string Radical { get; set; }
        //부수를 제외한 획수
        public int StrokesExceptRadical { get; set; }
        //총 획수
        public int TotalStrokes { get; set; }
        //hanja_dict.txt 원본 줄번호(1-based) — 검수 보고서(hanja_dict_issues.txt 등)와의 대조용
        //(파일 앞부분의 주석 35줄을 건너뛰므로 첫 항목의 줄번호는 36이다)
        public int LineNumber { get; set; }

        //뜻 표시 여부 — 빈 뜻 항목은 UI에서 훈 영역을 숨기는 데 사용
        public bool HasMeaning
        {
            get { return !string.IsNullOrEmpty(Meaning); }
        }

        //문자열 첫 글자의 유니코드 코드포인트를 반환한다 (surrogate pair 지원).
        public static int GetCodePoint(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;
            if (char.IsHighSurrogate(text[0]) && text.Length > 1)
                return char.ConvertToUtf32(text, 0);
            return text[0];
        }
    }
}
