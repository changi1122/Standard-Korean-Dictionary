using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Documents;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using 표준국어대사전.Classes;
using 표준국어대사전.Controls;
using 표준국어대사전.Utils;


namespace 표준국어대사전.Models
{
    [WinRT.GeneratedBindableCustomProperty]
    public partial class WordDetailItem : INotifyPropertyChanged
    {
        private string FONTFAMILY = "/Assets/Fonts/NanumBarunGothic-YetHangul.ttf#NanumBarunGothic YetHangul";
        private double FONTMAGNIFICATION = 1.0;
        private bool LabWordReaderEnabled = StorageManager.GetSetting<bool>(StorageManager.LabWordReaderEnabled);

        // 필터
        public bool IsExampleVisible = true;

        #region Toolbar
        public StackPanel ToolBarSP
        {
            get
            {
                StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                // ToolBar Buttons
                Button BtnFontDecrease= new Button {
                    Content = "",
                    FontSize = 18,
                    FontFamily = new FontFamily("/Assets/Fonts/iconfont.ttf#iconfont"),
                    Width = 36,
                    Height = 36,
                    Margin = new Thickness(5, 0, 2, 0),
                    Padding = new Thickness(0, 0, 0, 0),
                    Background = new SolidColorBrush(Colors.Transparent)  // 테마를 바꿔도 뒤 배경색을 그대로 따르도록
                };
                BtnFontDecrease.Click += BtnFontDecrease_Click;
                sp.Children.Add(BtnFontDecrease);

                Button BtnFontIncrease = new Button {
                    Content = "",
                    FontSize = 18,
                    FontFamily =
                    new FontFamily("/Assets/Fonts/iconfont.ttf#iconfont"),
                    Width = 36,
                    Height = 36,
                    Margin = new Thickness(2, 0, 2, 0),
                    Padding = new Thickness(0, 0, 0, 0),
                    Background = new SolidColorBrush(Colors.Transparent)  // 테마를 바꿔도 뒤 배경색을 그대로 따르도록
                };
                BtnFontIncrease.Click += BtnFontIncrease_Click;
                sp.Children.Add(BtnFontIncrease);

                Button BtnFilter = new Button { Width = 80, Height = 36, Margin = new Thickness(5, 0, 5, 0),
                                                Background = new SolidColorBrush(Colors.Transparent) };  // 테마를 바꿔도 뒤 배경색을 그대로 따르도록
                var res = Windows.ApplicationModel.Resources.ResourceLoader.GetForCurrentView();
                if (IsExampleVisible)
                    BtnFilter.Content = res.GetString("DC_BtnFilter_All");
                else
                    BtnFilter.Content = res.GetString("DC_BtnFilter_Meaning");
                BtnFilter.Click += BtnFilter_Click;

                sp.Children.Add(BtnFilter);

                // 단어장 추가/삭제 (실제 단어일 때만. 시작 화면 등 정적 페이지는 단어 코드가 없거나 음수)
                if (int.TryParse(target_code, out int code) && code > 0)
                {
                    Button BtnBookmark = new Button { Width = 36, Height = 36, Margin = new Thickness(0, 0, 5, 0),
                                                      Padding = new Thickness(0),
                                                      Background = new SolidColorBrush(Colors.Transparent) };
                    UpdateBookmarkButton(BtnBookmark);
                    BtnBookmark.Click += BtnBookmark_Click;
                    sp.Children.Insert(0, BtnBookmark);
                }

                return sp;
            }
        }

        #region 단어장
        private void BtnBookmark_Click(object sender, RoutedEventArgs e)
        {
            if (BookmarkManager.Contains(target_code))
                BookmarkManager.Remove(target_code);
            else
                BookmarkManager.Add(CreateBookmarkItem());

            UpdateBookmarkButton((Button)sender);
        }

        // 저장 여부에 따라 ☆/★ 아이콘과 툴팁·이름을 바꾼다
        private void UpdateBookmarkButton(Button button)
        {
            bool isBookmarked = BookmarkManager.Contains(target_code);
            var res = Windows.ApplicationModel.Resources.ResourceLoader.GetForCurrentView();
            string label = res.GetString(isBookmarked ? "BookmarkRemove" : "BookmarkAdd");

            button.Content = new FontIcon
            {
                FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
                Glyph = ((char)(isBookmarked ? 0xE735 : 0xE734)).ToString(),  // FavoriteStarFill / FavoriteStar
                FontSize = 18
            };
            ToolTipService.SetToolTip(button, label);
            Windows.UI.Xaml.Automation.AutomationProperties.SetName(button, label);
        }

        // 단어장 목록에서 보여 줄 품사·원어·대표 뜻풀이를 함께 저장한다
        private BookmarkItem CreateBookmarkItem()
        {
            string pos = (poses != null && poses.Count > 0) ? poses[0].pos : "";
            string definition = "";
            if (poses != null)
            {
                DefinitionItem first = poses.Where(p => p.patterns != null)
                                            .SelectMany(p => p.patterns)
                                            .Where(pattern => pattern.definitions != null)
                                            .SelectMany(pattern => pattern.definitions)
                                            .FirstOrDefault(d => !string.IsNullOrEmpty(d.definition));
                if (first != null)
                    // 뜻풀이 안의 링크 표시(<link target="…">단어</link>)는 글자만 남긴다
                    definition = System.Text.RegularExpressions.Regex.Replace(first.definition, "<[^>]+>", "");
            }

            return new BookmarkItem
            {
                TargetCode = target_code,
                Word = wordname,
                SupNo = sup_no,
                Pos = pos == "품사 없음" ? "" : pos,
                Origin = original_language,
                Definition = definition
            };
        }
        #endregion


        public void BtnFontDecrease_Click(object sender, RoutedEventArgs e)
        {
            // 0.1씩 더하고 빼면 부동소수점 오차가 쌓이므로(1.1 - 0.1 = 1.0000000000000002) 소수 첫째 자리로 반올림
            if (Math.Round(FONTMAGNIFICATION, 1) > 1.0)
                FONTMAGNIFICATION = Math.Round(FONTMAGNIFICATION - 0.1, 1);
            StorageManager.SetSetting<double>(StorageManager.FONTMAGNIFICATION, FONTMAGNIFICATION);
            RaisePropertyChanged("wordnameRTB");
            RaisePropertyChanged("pronsconjusRTB");
            RaisePropertyChanged("pronsSPWithReader");
            RaisePropertyChanged("conjusSPWithReader");
            RaisePropertyChanged("lexicalsRTB");
            RaisePropertyChanged("detailRTB");
            RaisePropertyChanged("originRTB");
            RaisePropertyChanged("normRTB");
            RaisePropertyChanged("relationRTB");
            RaisePropertyChanged("homeRTB");
        }

        public void BtnFontIncrease_Click(object sender, RoutedEventArgs e)
        {
            if (Math.Round(FONTMAGNIFICATION, 1) < 1.6)
                FONTMAGNIFICATION = Math.Round(FONTMAGNIFICATION + 0.1, 1);
            StorageManager.SetSetting<double>(StorageManager.FONTMAGNIFICATION, FONTMAGNIFICATION);
            RaisePropertyChanged("wordnameRTB");
            RaisePropertyChanged("pronsconjusRTB");
            RaisePropertyChanged("pronsSPWithReader");
            RaisePropertyChanged("conjusSPWithReader");
            RaisePropertyChanged("lexicalsRTB");
            RaisePropertyChanged("detailRTB");
            RaisePropertyChanged("originRTB");
            RaisePropertyChanged("normRTB");
            RaisePropertyChanged("relationRTB");
            RaisePropertyChanged("homeRTB");
        }

        public void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            IsExampleVisible = (IsExampleVisible) ? false : true;

            Button BtnFilter = sender as Button;
            var res = Windows.ApplicationModel.Resources.ResourceLoader.GetForCurrentView();
            if (IsExampleVisible)
                BtnFilter.Content = res.GetString("DC_BtnFilter_All");
            else
                BtnFilter.Content = res.GetString("DC_BtnFilter_Meaning");

            RaisePropertyChanged("detailRTB");
            RaisePropertyChanged("IsOriginVisible");
            RaisePropertyChanged("IsNormVisible");
            RaisePropertyChanged("IsRelationVisible");
            RaisePropertyChanged("IsHomeVisible");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void RaisePropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
        #endregion

        // 어원 문단 표시 여부
        public bool IsOriginExist = false;
        public Visibility IsOriginVisible
        {
            get { return (IsOriginExist && IsExampleVisible) ? Visibility.Visible : Visibility.Collapsed; }
        }

        // 규범 정보 문단 표시 여부
        public Visibility IsNormVisible
        {
            get { return (norms != null && norms.Count > 0 && IsExampleVisible) ? Visibility.Visible : Visibility.Collapsed; }
        }

        // 관용구 속담 문단 표시 여부
        public bool IsRelationExist = false;
        public Visibility IsRelationVisible
        {
            get { return (IsRelationExist && IsExampleVisible) ? Visibility.Visible : Visibility.Collapsed; }
        }

        // 시작 화면 표시 여부
        public Visibility IsHomeVisible
        {
            get { return (target_code == "-200") ? Visibility.Visible : Visibility.Collapsed; }
        }

        // 하이퍼링크 클릭 이벤트 핸들러
        TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> HandleHyperlinkClick;

        // 하이퍼링크가 가리킬 단어의 target_code를 빈 Run의 FontFamily 이름에 담아 둔다.
        // (클릭 처리기에서 마지막 Inline의 FontFamily.Source로 읽음, "0"이면 단어 이름으로 검색)
        // 링크 정보가 없어 target_code가 null이면 WinRT가 FontFamily 생성을 거부하므로 "0"으로 대체한다.
        private static Run TargetCodeRun(string target_code)
        {
            return new Run { FontFamily = new FontFamily(string.IsNullOrEmpty(target_code) ? "0" : target_code) };
        }
        // 최근 단어 클릭 이벤트 핸들러
        TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> HandleRecentWordClick;

        public WordDetailItem(TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> handleHyperlinkClick,
                              TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> handleRecentWordClick = null)
        {
            // 글꼴
            if (StorageManager.GetSetting<string>(StorageManager.DisplayFont) == "맑은 고딕")
                this.FONTFAMILY = "#Malgun Gothic";
            else
                this.FONTFAMILY = "/Assets/Fonts/NanumBarunGothic-YetHangul.ttf#NanumBarunGothic YetHangul";
            this.FONTMAGNIFICATION = StorageManager.GetSetting<double>(StorageManager.FONTMAGNIFICATION);
            this.FONTMAGNIFICATION = Math.Truncate(FONTMAGNIFICATION * 10) / 10;

            this.HandleHyperlinkClick = handleHyperlinkClick;
            this.HandleRecentWordClick = handleRecentWordClick;
        }

        // 코드 번호
        public string target_code;
        // 단어 명
        public string wordname { get; set; }
        // 어깨번호
        public int sup_no;
        // 원어
        public string original_language;               // 원어 전체 (조각을 이어 붙인 표시용 문자열)
        public List<OriginalLanguagePart> original_language_parts; // 원어 조각별 글자와 언어 (예: 沙果/한자, 나무/고유어)
        public string word_unit; // 단어, 관용구, 속담 등

        // 발음
        public List<string> prons;
        // 활용
        public List<ConjusItem> conjus;

        // 단어 관계
        public List<LexicalItem> lexicals;

        // 관사와 하위 항목
        public List<PosItem> poses;
        // 규범 정보
        public List<string> norms;
        // 어원
        public string origin;

        // 관용구 속담
        public List<RelationItem> relations;

        // 단어명 RTB
        public RichTextBlock wordnameRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock();

                Paragraph para = new Paragraph { FontFamily = new FontFamily(FONTFAMILY) };
                if (wordname != null)
                    para.Inlines.Add(new Run { Text = wordname, FontSize = 32 * FONTMAGNIFICATION });
                if (sup_no != 0)
                    para.Inlines.Add(new Run { Text = NumberConvertor.ToSup(sup_no), FontSize = 32 * FONTMAGNIFICATION,
                                               FontFamily = new FontFamily("Arial") });
                if (!string.IsNullOrEmpty(original_language))
                {
                    if (original_language_parts != null && original_language_parts.Count > 0)
                    {
                        para.Inlines.Add(new Run { Text = " " });
                        para.Inlines.Add(new InlineUIContainer { Child = CreateOriginalLanguageButton() });
                    }
                    else
                        para.Inlines.Add(new Run { Text = $" ({original_language})", FontSize = 18 * FONTMAGNIFICATION });
                }
                rtb.Blocks.Add(para);

                return rtb;
            }
        }

        // 원어 버튼: 마우스를 올리면 툴팁, 클릭·탭·Enter로 플라이아웃을 열어 원어 테이블을 보여 준다.
        private HyperlinkButton CreateOriginalLanguageButton()
        {
            HyperlinkButton button = new HyperlinkButton
            {
                Content = $"({original_language})",
                FontSize = 18 * FONTMAGNIFICATION,
                FontFamily = new FontFamily(FONTFAMILY),
                Padding = new Thickness(0),
                Margin = new Thickness(0, 0, 0, -4),  // 표제어 기준선에 맞춤
                IsTabStop = true
            };
            Windows.UI.Xaml.Automation.AutomationProperties.SetName(button, $"{GetOriginalLanguageTitle()} {original_language}");

            // 툴팁과 플라이아웃은 같은 요소를 공유할 수 없어 각각 만든다
            Grid tooltipPanel = CreateOriginalLanguagePanel();
            Grid flyoutPanel = CreateOriginalLanguagePanel();
            ToolTipService.SetToolTip(button, new ToolTip { Content = tooltipPanel });

            Flyout flyout = new Flyout { Content = flyoutPanel };
            Windows.UI.Xaml.Controls.Primitives.FlyoutBase.SetAttachedFlyout(button, flyout);
            button.Click += (sender, e) => Windows.UI.Xaml.Controls.Primitives.FlyoutBase.ShowAttachedFlyout((FrameworkElement)sender);

            // 한자 세부 정보(뜻·부수·획수)는 HanjaDatabase를 실제로 이 버튼이 만들어질 때 1회 로드한다(지연 로딩 싱글톤).
            // 아직 로드 중이면 완료 콜백에서 두 패널의 테이블을 한자 정보까지 채워 다시 그린다.
            if (HanjaDatabase.Current == null)
            {
                HanjaDatabase.EnsureLoaded(() =>
                {
                    if (HanjaDatabase.Current == null)
                        return;   // 로드 실패: 글자만 표시된 테이블 유지
                    FillOriginalLanguagePanel(tooltipPanel);
                    FillOriginalLanguagePanel(flyoutPanel);
                });
            }

            return button;
        }

        // 원어 세부 정보 패널: 한자가 여러 글자·여러 구간을 담을 테이블 홀더(스크롤).
        // 테이블 내용은 FillOriginalLanguagePanel이 채우며, 한자 데이터 로딩 완료 후 다시 호출되어 재구성될 수 있다.
        private Grid CreateOriginalLanguagePanel()
        {
            Grid grid = new Grid();

            // 구간이 많아 너비가 넘어가면 가로 스크롤
            ScrollViewer scroller = new ScrollViewer
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
                MaxWidth = 420 * FONTMAGNIFICATION,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            Grid table = new Grid();
            // 가로 스크롤바가 생기면 그 높이(약 12~17px)만큼 아래쪽이 가려지므로,
            // 콘텐츠 최하단에 스크롤바 두께보다 큰 여백 띠를 비워 두어 어종 라벨 행이 가려지지 않게 한다.
            table.Margin = new Thickness(0, 0, 0, 20);
            scroller.Content = table;
            grid.Children.Add(scroller);

            // 데이터 로딩 완료 후 이 패널을 다시 채울 때 테이블만 교체하기 위한 표식
            grid.Tag = table;

            FillOriginalLanguagePanel(grid);
            return grid;
        }

        // 원어 패널의 테이블(행 = 원어 글자/어종 이름 2행, 열 = 어종 구간별)을 채운다.
        // 한자 데이터가 아직 없으면 한자 글자만 표시되고, 로딩 완료 후 이 메서드가 다시 호출되어 세부 정보가 채워진다.
        private void FillOriginalLanguagePanel(Grid panel)
        {
            Grid table = panel.Tag as Grid;
            if (table == null)
                return;

            table.Children.Clear();
            table.ColumnDefinitions.Clear();
            table.RowDefinitions.Clear();
            table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 원어 글자
            table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 어종 이름

            FontFamily fontFamily = new FontFamily(FONTFAMILY);
            List<OriginalLanguagePart> parts = original_language_parts;
            int column = 0;
            foreach (OriginalLanguagePart part in parts)
            {
                table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                // 병기 구분 기호(예: 沙果 / 砂果의 '/')는 원어가 아니므로 '또는' 세로 구분선으로 그린다
                if (part.IsAlternativeSeparator)
                {
                    FrameworkElement separator = CreateOriginalLanguageSeparator(fontFamily);
                    Grid.SetColumn(separator, column);
                    Grid.SetRowSpan(separator, 2);
                    table.Children.Add(separator);
                    column++;
                    continue;
                }

                bool isLast = column == parts.Count - 1
                              || parts[column + 1].IsAlternativeSeparator;

                // 윗행: 원어 글자칸 — Border는 칸을 꽉 채우고(구분선이 행 높이만큼 그려지게), 내용은 안에서 가운데 정렬
                Border contentCell = new Border
                {
                    BorderThickness = new Thickness(0, 0, isLast ? 0 : 1, 0),
                    BorderBrush = ThemeHelper.GetBrush("BorderBrush"),
                    Padding = new Thickness(10 * FONTMAGNIFICATION, 8 * FONTMAGNIFICATION, 10 * FONTMAGNIFICATION, 8 * FONTMAGNIFICATION)
                };
                Grid.SetColumn(contentCell, column);
                Grid.SetRow(contentCell, 0);

                if (part.language_type == "한자")
                    contentCell.Child = CreateHanjaCell(part.text, fontFamily);
                else
                    contentCell.Child = new TextBlock
                    {
                        Text = part.text, FontSize = 14 * FONTMAGNIFICATION, FontFamily = fontFamily,
                        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                    };
                table.Children.Add(contentCell);

                // 아랫행: 어종 이름칸 (굵은 글씨) — Border는 칸을 꽉 채워 가로 실선이 칸 폭만큼 그려지게
                Border footerCell = new Border
                {
                    BorderThickness = new Thickness(0, 1, isLast ? 0 : 1, 0),
                    BorderBrush = ThemeHelper.GetBrush("BorderBrush"),
                    Padding = new Thickness(10 * FONTMAGNIFICATION, 4 * FONTMAGNIFICATION, 10 * FONTMAGNIFICATION, 4 * FONTMAGNIFICATION)
                };
                Grid.SetColumn(footerCell, column);
                Grid.SetRow(footerCell, 1);
                footerCell.Child = new TextBlock
                {
                    Text = part.language_type, FontWeight = Windows.UI.Text.FontWeights.Bold,
                    FontSize = 12 * FONTMAGNIFICATION, FontFamily = fontFamily,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                };
                table.Children.Add(footerCell);

                column++;
            }
        }

        // 한자 구간칸: 한자 글자마다 3단(한자 크게 / 뜻+음 작게 / 부수·총획 더 작게·옅게)을 가로로 나란히 보여 준다.
        // 뜻이 콤마로 여러 개인 경우(예: "다할 극, 극진할 극") 줄마다 하나씩 보여 주는데,
        // 행 정렬 Grid를 써서 글자마다 뜻 줄 수가 달라도 한자·뜻·부수 각 행의 높이가 통일되게 맞춘다.
        // 한자 데이터가 없거나 항목을 찾지 못한 글자는 한자 글자만 표시한다.
        private FrameworkElement CreateHanjaCell(string text, FontFamily fontFamily)
        {
            // 1단계: 글자를 나누고 데이터를 찾아 뜻·부수·총획 정보를 모은다 (줄 수를 미리 알아야 행 정의가 정해짐)
            List<string> hanjas = new List<string>(EnumerateTextElements(text));
            int charCount = hanjas.Count;

            List<List<string>> meaningsPerChar = new List<List<string>>();
            List<string> radicalLines = new List<string>();
            int maxMeaningCount = 0;
            foreach (string hanja in hanjas)
            {
                HanjaInfo info = FindOriginalLanguageHanja(hanja);

                // 뜻(훈) — 데이터에 독음이 이미 포함되어 있다 (예: "다할 극"). 빈 뜻은 건너뛴다.
                List<string> meanings = new List<string>();
                if (info != null && info.HasMeaning)
                {
                    foreach (string rawMeaning in info.Meaning.Split(','))
                    {
                        string meaning = rawMeaning.Trim();
                        if (meaning.Length > 0)
                            meanings.Add(meaning);
                    }
                }
                meaningsPerChar.Add(meanings);
                if (meanings.Count > maxMeaningCount)
                    maxMeaningCount = meanings.Count;

                // 부수·총획 — 없는 값은 생략하고 전체가 비었으면 줄을 숨긴다
                List<string> strokeParts = new List<string>();
                if (info != null)
                {
                    if (!string.IsNullOrEmpty(info.Radical))
                        strokeParts.Add($"부수 {info.Radical}");
                    if (info.TotalStrokes > 0)
                        strokeParts.Add($"총획 {info.TotalStrokes}");
                }
                radicalLines.Add(strokeParts.Count > 0 ? string.Join(" / ", strokeParts) : null);
            }

            // 2단계: 행 = [한자] + [뜻 × maxMeaningCount] + [부수·총획], 열 = 글자별 Grid.
            // 각 행 높이가 글자 전체에서 공유되므로 옆 글자의 뜻 줄 수가 달라져도 한자 높이가 어긋나지 않는다.
            Grid cellGrid = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            for (int i = 0; i < charCount; i++)
                cellGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            cellGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 한자
            for (int r = 0; r < maxMeaningCount; r++)
                cellGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 뜻
            cellGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 부수·총획

            for (int i = 0; i < charCount; i++)
            {
                // 글자 사이 간격 (열별 왼쪽 여백)
                double sideMargin = i == 0 ? 0 : 12 * FONTMAGNIFICATION;

                TextBlock hanjaText = new TextBlock
                {
                    Text = hanjas[i], FontSize = 20 * FONTMAGNIFICATION, FontFamily = fontFamily,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(sideMargin, 0, 0, 0)
                };
                Grid.SetRow(hanjaText, 0);
                Grid.SetColumn(hanjaText, i);
                cellGrid.Children.Add(hanjaText);

                for (int r = 0; r < meaningsPerChar[i].Count; r++)
                {
                    TextBlock meaningText = new TextBlock
                    {
                        Text = meaningsPerChar[i][r], FontSize = 12 * FONTMAGNIFICATION, FontFamily = fontFamily,
                        Opacity = 0.85, HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(sideMargin, r == 0 ? 2 : 1, 0, 0)
                    };
                    Grid.SetRow(meaningText, r + 1);
                    Grid.SetColumn(meaningText, i);
                    cellGrid.Children.Add(meaningText);
                }

                if (radicalLines[i] != null)
                {
                    TextBlock radicalText = new TextBlock
                    {
                        Text = radicalLines[i], FontSize = 11 * FONTMAGNIFICATION, FontFamily = fontFamily,
                        Opacity = 0.6, HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(sideMargin, 1, 0, 0)
                    };
                    Grid.SetRow(radicalText, maxMeaningCount + 1);
                    Grid.SetColumn(radicalText, i);
                    cellGrid.Children.Add(radicalText);
                }
            }

            return cellGrid;
        }

        // 한자 글자 하나로 한자 사전 항목을 찾는다. 같은 한자의 독음이 여러 개면(예: 車 = 거/차)
        // 이 단어의 발음(prons)에 독음이 포함된 항목을 고르고, 없으면 첫 항목(독음 순서상 처음)을 쓴다.
        private HanjaInfo FindOriginalLanguageHanja(string hanja)
        {
            HanjaDatabase db = HanjaDatabase.Current;
            if (db == null)
                return null;

            HanjaInfo[] readings = db.GetByHanja(hanja);
            if (readings == null)
                return null;
            if (readings.Length == 1)
                return readings[0];

            if (prons != null)
            {
                foreach (string pron in prons)
                {
                    if (string.IsNullOrEmpty(pron))
                        continue;
                    foreach (HanjaInfo info in readings)
                    {
                        if (!string.IsNullOrEmpty(info.Reading) && pron.Contains(info.Reading))
                            return info;
                    }
                }
            }
            return readings[0];
        }

        // 문자열을 글자 단위로 나눈다 (U+FFFF 초과 한자 = surrogate pair 1글자를 1 요소로)
        private static IEnumerable<string> EnumerateTextElements(string text)
        {
            if (string.IsNullOrEmpty(text))
                yield break;
            System.Globalization.TextElementEnumerator enumerator = System.Globalization.StringInfo.GetTextElementEnumerator(text);
            while (enumerator.MoveNext())
                yield return (string)enumerator.Current;
        }

        // 뜻풀이마다 처음에 보여 줄 예문 개수
        private const int EXAMPLE_PREVIEW_COUNT = 3;

        // 숨긴 예문을 펼치고 접는 '더 보기' 링크 문단.
        // RichTextBlock은 블록 단위로 숨길 수 없어서, 누를 때마다 숨긴 문단을 이 링크 바로 앞에 넣었다 뺀다.
        private Paragraph CreateExampleToggle(RichTextBlock rtb, List<Paragraph> hiddenExamples)
        {
            // 예문·관계어 흐름에 끼어들지 않도록 오른쪽 끝에 붙인다
            Paragraph toggle = new Paragraph { Margin = new Thickness(30, 0, 10, 4), FontSize = 13 * FONTMAGNIFICATION,
                                               FontFamily = new FontFamily(FONTFAMILY), TextAlignment = TextAlignment.Right };
            string collapsedText = $"더 보기 ({hiddenExamples.Count}) ▾";
            Run label = new Run { Text = collapsedText };
            Hyperlink link = new Hyperlink();
            link.Inlines.Add(label);

            bool expanded = false;
            link.Click += (sender, args) =>
            {
                if (expanded)
                {
                    foreach (Paragraph p in hiddenExamples)
                        rtb.Blocks.Remove(p);
                    label.Text = collapsedText;
                }
                else
                {
                    int index = rtb.Blocks.IndexOf(toggle);
                    for (int i = 0; i < hiddenExamples.Count; i++)
                        rtb.Blocks.Insert(index + i, hiddenExamples[i]);
                    label.Text = "접기 ▴";
                }
                expanded = !expanded;
            };

            toggle.Inlines.Add(link);
            return toggle;
        }

        // 네모 안 숫자 (예: 문형 묶음 번호). 유니코드에 해당 문자가 없어 Border로 그린다.
        private Border CreateNumberBadge(int number)
        {
            Border badge = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(255, 0x66, 0x66, 0x66)),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(5 * FONTMAGNIFICATION, 1, 5 * FONTMAGNIFICATION, 1),
                Margin = new Thickness(0, 0, 6, -4),  // 본문 기준선에 맞춤
                Child = new TextBlock
                {
                    Text = number.ToString(),
                    Foreground = new SolidColorBrush(Colors.White),
                    FontWeight = Windows.UI.Text.FontWeights.Bold,
                    FontSize = 14 * FONTMAGNIFICATION,
                    FontFamily = new FontFamily(FONTFAMILY)
                }
            };
            Windows.UI.Xaml.Automation.AutomationProperties.SetName(badge, number.ToString());
            return badge;
        }

        // 섹션 제목 앞 아이콘: 파란 원 안에 흰 꺾쇠 (Windows 아이콘 글꼴의 ChevronRight, U+E76C)
        private Border CreateSectionIcon()
        {
            double diameter = 18 * FONTMAGNIFICATION;
            return new Border
            {
                Width = diameter,
                Height = diameter,
                CornerRadius = new CornerRadius(diameter / 2),
                Background = new SolidColorBrush(Color.FromArgb(255, 0x2E, 0x7D, 0xF6)),
                Margin = new Thickness(0, 0, 8, -2),  // 제목 기준선에 맞춤
                Child = new FontIcon
                {
                    Glyph = ((char)0xE76C).ToString(),  // ChevronRight
                    FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
                    FontSize = 9 * FONTMAGNIFICATION,
                    FontWeight = Windows.UI.Text.FontWeights.Bold,
                    Foreground = new SolidColorBrush(Colors.White),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
        }

        // 테두리만 있는 네모 라벨 (예: 관용구, 속담). 글자색은 지정하지 않아 테마 기본 글자색을 따른다.
        private Border CreateOutlinedLabel(string text)
        {
            return new Border
            {
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x99, 0x80, 0x80, 0x80)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(2),
                Padding = new Thickness(4 * FONTMAGNIFICATION, 0, 4 * FONTMAGNIFICATION, 1),
                Margin = new Thickness(0, 0, 6, -5),  // 본문 기준선에 맞춤
                Child = new TextBlock
                {
                    Text = text,
                    FontSize = 13 * FONTMAGNIFICATION,
                    FontFamily = new FontFamily(FONTFAMILY)
                }
            };
        }

        // ─ 또는 ─ 형태의 세로 구분선 (병기 구간 사이, 테이블 두 행을 세로로 지남)
        private static FrameworkElement CreateOriginalLanguageSeparator(FontFamily fontFamily)
        {
            Grid separator = new Grid { Margin = new Thickness(2, 2, 2, 2) };
            separator.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            separator.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            separator.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Windows.UI.Xaml.Shapes.Rectangle top = new Windows.UI.Xaml.Shapes.Rectangle
            {
                Width = 1, Fill = ThemeHelper.GetBrush("BorderBrush"),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Stretch
            };
            Windows.UI.Xaml.Shapes.Rectangle bottom = new Windows.UI.Xaml.Shapes.Rectangle
            {
                Width = 1, Fill = ThemeHelper.GetBrush("BorderBrush"),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Stretch
            };
            Grid.SetRow(top, 0);
            Grid.SetRow(bottom, 2);

            string orText = Windows.ApplicationModel.Resources.ResourceLoader.GetForCurrentView().GetString("OriginalLanguageOr");
            TextBlock label = new TextBlock
            {
                Text = string.IsNullOrEmpty(orText) ? "또는" : orText,
                FontFamily = fontFamily, FontSize = 10, Opacity = 0.7, Margin = new Thickness(4, 2, 4, 2),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(label, 1);

            separator.Children.Add(top);
            separator.Children.Add(label);
            separator.Children.Add(bottom);
            return separator;
        }

        private static string GetOriginalLanguageTitle()
        {
            string title = Windows.ApplicationModel.Resources.ResourceLoader.GetForCurrentView().GetString("OriginalLanguageTitle");
            return string.IsNullOrEmpty(title) ? "원어" : title;
        }

        // 발음 및 활용 RTB (단어 읽기 기능 비활성화시 사용)
        public RichTextBlock pronsconjusRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock { TextWrapping = TextWrapping.Wrap };

                if (LabWordReaderEnabled == false)
                {
                    // 발음
                    if (prons != null && prons.Count > 0) // 발음 정보 없는 예외 처리
                    {
                        Paragraph pProns = new Paragraph { FontSize = 16 * FONTMAGNIFICATION, FontFamily = new FontFamily(FONTFAMILY),
                                                           Margin = new Thickness(0, 4, 0, 4) };
                        pProns.Inlines.Add(new Run { Text = "발음  ", FontWeight = Windows.UI.Text.FontWeights.Bold });

                        pProns.Inlines.Add(new Run { Text = "[" });
                        for (int i = 0; i < prons.Count; i++)
                        {
                            pProns.Inlines.Add(new Run { Text = prons[i] });
                            if (i != prons.Count - 1)
                            {
                                pProns.Inlines.Add(new Run { Text = "/" });
                            }
                        }
                        pProns.Inlines.Add(new Run { Text = "]" });
                        rtb.Blocks.Add(pProns);
                    }

                    // 활용
                    if (conjus != null) // 활용 정보 없는 예외 처리
                    {
                        Paragraph pConjus = new Paragraph { FontSize = 16 * FONTMAGNIFICATION, FontFamily = new FontFamily(FONTFAMILY),
                                                            Margin = new Thickness(0, 4, 0, 4) };
                        pConjus.Inlines.Add(new Run { Text = "활용  ", FontWeight = Windows.UI.Text.FontWeights.Bold });

                        for (int i = 0; i < conjus.Count; i++)
                        {
                            pConjus.Inlines.Add(new Run { Text = conjus[i].conjus });

                            if (conjus[i].conju_prons != null)
                            {
                                pConjus.Inlines.Add(new Run { Text = "[" });
                                for (int j = 0; j < conjus[i].conju_prons.Count; j++)
                                {
                                    pConjus.Inlines.Add(new Run { Text = conjus[i].conju_prons[j] });
                                    if (j != conjus[i].conju_prons.Count - 1)
                                    {
                                        pConjus.Inlines.Add(new Run { Text = "/" });
                                    }
                                }
                                pConjus.Inlines.Add(new Run { Text = "]" });
                            }

                            if (conjus[i].abbreviations != null)
                            {
                                // 준말
                                List<AbbreviationItem> abbreviations = conjus[i].abbreviations;
                                for (int j = 0; j < abbreviations.Count; j++)
                                {
                                    pConjus.Inlines.Add(new Run { Text = $"({abbreviations[j].abbreviations}" });
                                    if (abbreviations[j].abbreviation_prons != null)
                                    {
                                        pConjus.Inlines.Add(new Run { Text = "[" });
                                        for (int k = 0; k < abbreviations[j].abbreviation_prons.Count; k++)
                                        {
                                            pConjus.Inlines.Add(new Run { Text = abbreviations[j].abbreviation_prons[k] });
                                            if (k != abbreviations[j].abbreviation_prons.Count - 1)
                                            {
                                                pConjus.Inlines.Add(new Run { Text = "/" });
                                            }
                                        }
                                        pConjus.Inlines.Add(new Run { Text = "]" });
                                    }
                                    pConjus.Inlines.Add(new Run { Text = ")" });
                                }
                            }

                            if (conjus.Count - i != 1)
                                pConjus.Inlines.Add(new Run { Text = ", " });
                        }
                        rtb.Blocks.Add(pConjus);
                    }
                }

                if (rtb.Blocks.Count == 0)
                    return null;

                return rtb;
            }
        }
        
        // 발음 SP
        public StackPanel pronsSPWithReader
        {
            get
            {
                StackPanel sp = null;

                // null 예외
                if (prons == null || prons.Count == 0)
                    return null;

                if (LabWordReaderEnabled)
                {
                    sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 4) };

                    TextBlock title = new TextBlock { Text = "발음", Margin = new Thickness(0, 0, 10, 0), FontSize = 16 * FONTMAGNIFICATION,
                                                      FontWeight = Windows.UI.Text.FontWeights.Bold, FontFamily = new FontFamily(FONTFAMILY) };
                    sp.Children.Add(title);
                    sp.Children.Add(new PronunciationBlock { WordItems = prons, FontFamily = new FontFamily(FONTFAMILY),
                                                             IsReaderEnabled = LabWordReaderEnabled });
                }

                return sp;
            }
        }

        // 활용 SP
        public StackPanel conjusSPWithReader
        {
            get
            {
                StackPanel sp = null;

                // null 예외
                if (conjus == null)
                    return null;

                if (LabWordReaderEnabled)
                {
                    sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 4) };

                    TextBlock title = new TextBlock { Text = "활용", Margin = new Thickness(0, 0, 10, 0), FontSize = 16 * FONTMAGNIFICATION,
                                                      FontWeight = Windows.UI.Text.FontWeights.Bold, FontFamily = new FontFamily(FONTFAMILY) };
                    sp.Children.Add(title);

                    for (int i = 0; i < conjus.Count; i++)
                    {
                        sp.Children.Add(new TextBlock { Text = conjus[i].conjus, FontSize = 16 * FONTMAGNIFICATION,
                                                        FontFamily = new FontFamily(FONTFAMILY) });

                        if (conjus[i].conju_prons != null)
                        {
                            sp.Children.Add(new PronunciationBlock { WordItems = conjus[i].conju_prons, IsReaderEnabled = LabWordReaderEnabled,
                                                                     FontFamily = new FontFamily(FONTFAMILY) });
                        }

                        if (conjus[i].abbreviations != null)
                        {
                            // 준말
                            List<AbbreviationItem> abbreviations = conjus[i].abbreviations;
                            for (int j = 0; j < abbreviations.Count; j++)
                            {
                                sp.Children.Add(new TextBlock { Text = "(" + abbreviations[j].abbreviations, FontSize = 16 * FONTMAGNIFICATION,
                                                                FontFamily = new FontFamily(FONTFAMILY) });
                                if (abbreviations[j].abbreviation_prons != null)
                                    sp.Children.Add(new PronunciationBlock { WordItems = abbreviations[j].abbreviation_prons, IsReaderEnabled = LabWordReaderEnabled,
                                                                             FontFamily = new FontFamily(FONTFAMILY) });
                                sp.Children.Add(new TextBlock { Text = ")", FontSize = 16 * FONTMAGNIFICATION, FontFamily = new FontFamily(FONTFAMILY) });
                            }
                        }
                        if (conjus.Count - i != 1)
                            sp.Children.Add(new TextBlock { Text = ",", Margin = new Thickness(0, 0, 6, 0), FontSize = 16 * FONTMAGNIFICATION,
                                                            FontFamily = new FontFamily(FONTFAMILY) });
                    }
                }

                return sp;
            }
        }

        // 단어 관계 RTB
        public RichTextBlock lexicalsRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock { Margin = new Thickness(0, 4, 0, 4) };

                // null 예외
                if (lexicals == null || lexicals.Count == 0)
                    return null;

                List<Paragraph> paras = new List<Paragraph>();
                for (int i = 0; i < lexicals.Count; i++)
                {
                    if (i != 0 && lexicals[i - 1].type == lexicals[i].type)
                    {
                        paras[paras.Count - 1].Inlines.Add(new Run { Text = ", " });

                        Hyperlink link = new Hyperlink();
                        string word = lexicals[i].word, number = "";
                        if (NumberConvertor.SplitWord(ref word, ref number))
                        {
                            link.Inlines.Add(new Run { Text = word });
                            link.Inlines.Add(new Run { Text = NumberConvertor.ToSup(number), FontFamily = new FontFamily("Arial") });
                        }
                        else
                            link.Inlines.Add(new Run { Text = lexicals[i].word });
                        link.Inlines.Add(TargetCodeRun(lexicals[i].target_code));
                        link.Click += HandleHyperlinkClick;
                        paras[paras.Count - 1].Inlines.Add(link);
                    }
                    else // 첫 단어
                    {
                        Paragraph para = new Paragraph { Margin = new Thickness(0, 0, 0, 4), FontSize = 16 * FONTMAGNIFICATION,
                                                         FontFamily = new FontFamily(FONTFAMILY) };

                        para.Inlines.Add(new Run { Text = $"「{lexicals[i].type}」 ", FontWeight = Windows.UI.Text.FontWeights.Bold });

                        Hyperlink link = new Hyperlink();
                        string word = lexicals[i].word, number = "";
                        if (NumberConvertor.SplitWord(ref word, ref number))
                        {
                            link.Inlines.Add(new Run { Text = word });
                            link.Inlines.Add(new Run { Text = NumberConvertor.ToSup(number), FontFamily = new FontFamily("Arial") });
                        }
                        else
                            link.Inlines.Add(new Run { Text = lexicals[i].word });
                        link.Inlines.Add(TargetCodeRun(lexicals[i].target_code));
                        link.Click += HandleHyperlinkClick;
                        para.Inlines.Add(link);

                        paras.Add(para);
                    }
                }

                for (int i = 0; i < paras.Count; i++)
                {
                    paras[i].Inlines.Add(new Run { Text = " " });
                    rtb.Blocks.Add(paras[i]);
                }

                return rtb;
            }
        }

        // 뜻풀이 RTB
        public RichTextBlock detailRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock();

                // 예외
                if (poses == null)
                    return rtb;

                // 관사와 하위 항목
                for (int i = 0; i < poses.Count; i++)
                {
                    Paragraph para = new Paragraph { Margin = new Thickness(0, 40, 0, 0), FontSize = 20 * FONTMAGNIFICATION,
                                                     FontWeight = Windows.UI.Text.FontWeights.Bold, FontFamily = new FontFamily(FONTFAMILY) };

                    // 관사 번호
                    if (1 < poses.Count)
                    {
                        para.Inlines.Add(new Run { Text = $"[{NumberConvertor.ToRoman(i + 1)}] " });
                    }

                    // 관용구·속담은 품사가 '구'로 오므로 웹 사전처럼 [관용구], [속담]으로 표시
                    if (word_unit == "관용구" || word_unit == "속담")
                    {
                        para.Inlines.Add(new Run { Text = $"[{word_unit}]" });
                        rtb.Blocks.Add(para);
                    }
                    else if (poses[i].pos != "품사 없음")
                    {
                        para.Inlines.Add(new Run { Text = $"「{poses[i].pos}」" });
                        rtb.Blocks.Add(para);
                    }

                    // 예외
                    if (poses[i].patterns == null)
                       continue;

                    // 문형 정보와 하위 항목
                    List<PatternItem> patterns = poses[i].patterns;

                    for (int j = 0; j < patterns.Count; j++)
                    {
                        Paragraph para2 = new Paragraph { Margin = new Thickness(20, 30, 0, 10), FontSize = 18 * FONTMAGNIFICATION,
                                                          FontFamily = new FontFamily(FONTFAMILY) };

                        // 문형 번호 (웹 사전처럼 회색 네모 안 숫자)
                        if (1 < patterns.Count)
                        {
                            para2.Inlines.Add(new InlineUIContainer { Child = CreateNumberBadge(j + 1) });
                        }

                        for (int k = 0; k < patterns[j].pattern.Count; k++)
                            para2.Inlines.Add(new Run { Text = $"【{patterns[j].pattern[k]}】" });
                        // 문형 적용 문법 정보
                        if (patterns[j].grammar != null)
                            para2.Inlines.Add(new Run { Text = $" (({patterns[j].grammar}))" });

                        if (patterns.Count != 1 || patterns[j].pattern.Count > 0 || patterns[j].grammar != null)
                            rtb.Blocks.Add(para2);

                        // 예외
                        if (patterns[j].definitions == null)
                            continue;

                        // 정의
                        List<DefinitionItem> definitions = patterns[j].definitions;
                        for (int k = 0; k < definitions.Count; k++)
                        {
                            List<string> OutputList = new List<string>();

                            // cat 전문 분야
                            if (patterns[j].definitions[k].cat != null)
                                OutputList.Add("&FOS015" + $"『{patterns[j].definitions[k].cat}』 ");

                            // sense_pattern_info 정의 문형
                            if (patterns[j].definitions[k].sense_patterns != null)
                                foreach (string sensePattern in patterns[j].definitions[k].sense_patterns)
                                    OutputList.Add("&FOS015" + $"【{sensePattern}】 ");

                            // sense_grammar 정의에 참고하는 말
                            if (patterns[j].definitions[k].sense_grammars != null)
                                foreach (string senseGrammar in patterns[j].definitions[k].sense_grammars)
                                    OutputList.Add("&FOS015" + $"(({senseGrammar})) ");

                            // 글꼴 크기가 다른 경우
                            string cloneDefinition = definitions[k].definition;
                            while (true)
                            {
                                if (!cloneDefinition.Contains("<sub style='font-size:"))
                                {
                                    OutputList.Add("&FOS015" + cloneDefinition);
                                    break;
                                }
                                else
                                {
                                    if (cloneDefinition.IndexOf("<sub style='font-size:") != 0)
                                    {
                                        OutputList.Add("&FOS015" + cloneDefinition.Substring(0, cloneDefinition.IndexOf("<sub style='font-size:")));
                                        cloneDefinition = cloneDefinition.Substring(cloneDefinition.IndexOf("<sub style='font-size:"));
                                    }
                                    string fontsize = cloneDefinition.Substring(cloneDefinition.IndexOf("<sub style='font-size:") + 22, cloneDefinition.IndexOf("px;'>") - cloneDefinition.IndexOf("<sub style='font-size:") - 22);
                                    if (fontsize.Length == 1)
                                        fontsize = "00" + fontsize;
                                    else if (fontsize.Length == 2)
                                        fontsize = "0" + fontsize;
                                    OutputList.Add("&FOS" + fontsize + cloneDefinition.Substring(cloneDefinition.IndexOf("<sub style='font-size:") + 29, cloneDefinition.IndexOf("</sub>") - cloneDefinition.IndexOf("<sub style='font-size:") - 29));
                                    cloneDefinition = cloneDefinition.Substring(cloneDefinition.IndexOf("</sub>") + 6);
                                }
                            }

                            // 위첨자
                            for (int su = 0; su < OutputList.Count; su++)
                            {
                                while (OutputList[su].Contains("<sup") && OutputList[su].Contains("</sup>"))
                                {
                                    string output = OutputList[su];
                                    OutputList.RemoveAt(su);

                                    string fontsize = "015"; //default
                                    if (output.StartsWith("&FOS"))
                                        fontsize = output.Substring(4, 3);
                                    string text = output.Substring(output.IndexOf(">", output.IndexOf("<sup")) + 1, output.IndexOf("</sup>") - output.IndexOf(">", output.IndexOf("<sup")) - 1);

                                    OutputList.Insert(su, output.Substring(0, output.IndexOf("<sup")));
                                    OutputList.Insert(su + 1, "&SUP" + fontsize + text);
                                    OutputList.Insert(su + 2, "&FOS" + fontsize + output.Substring(output.IndexOf("</sup>") + 6));
                                }
                            }

                            // 하이퍼텍스트
                            for (int ht = 0; ht < OutputList.Count; ht++)
                            {
                                while (OutputList[ht].Contains("<link") && OutputList[ht].Contains("</link>"))
                                {
                                    string output = OutputList[ht];
                                    OutputList.RemoveAt(ht);

                                    string fontsize = "015"; //default
                                    if (output.StartsWith("&FOS"))
                                        fontsize = output.Substring(4, 3);
                                    string target = output.Substring(output.IndexOf("\"", output.IndexOf("<link")) + 1, output.IndexOf("\"", output.IndexOf("\"") + 1) - output.IndexOf("\"", output.IndexOf("<link")) - 1);
                                    string text = output.Substring(output.IndexOf(">", output.IndexOf("<link")) + 1, output.IndexOf("</link>") - output.IndexOf(">", output.IndexOf("<link")) - 1);

                                    OutputList.Insert(ht, output.Substring(0, output.IndexOf("<link")));
                                    OutputList.Insert(ht + 1, "&HLK" + fontsize + $"<{target}>" + text);
                                    OutputList.Insert(ht + 2, "&FOS" + fontsize + output.Substring(output.IndexOf("</link>") + 7));
                                }
                            }

                            // 이탤릭체
                            for (int it = 0; it < OutputList.Count; it++)
                            {
                                while (true)
                                {
                                    if (!OutputList[it].Contains("<I>") && !OutputList[it].Contains("<i>"))
                                        break;
                                    else if (OutputList[it].Contains("<I>"))
                                    {
                                        string output = OutputList[it];
                                        OutputList.RemoveAt(it);
                                        string fontsize = "015"; //default
                                        if (output.StartsWith("&FOS"))
                                            fontsize = output.Substring(4, 3);
                                        OutputList.Insert(it, output.Substring(0, output.IndexOf("<I>")));
                                        output = output.Substring(output.IndexOf("<I>"));
                                        OutputList.Insert(it + 1, "&ITA" + fontsize + output.Substring(output.IndexOf("<I>") + 3, output.IndexOf("</I>") - output.IndexOf("<I>") - 3));
                                        OutputList.Insert(it + 2, "&FOS" + fontsize + output.Substring(output.IndexOf("</I>") + 4));
                                    }
                                    else
                                    {
                                        string output = OutputList[it];
                                        OutputList.RemoveAt(it);
                                        string fontsize = "015"; //default
                                        if (output.StartsWith("&FOS"))
                                            fontsize = output.Substring(4, 3);
                                        OutputList.Insert(it, output.Substring(0, output.IndexOf("<i>")));
                                        output = output.Substring(output.IndexOf("<i>"));
                                        OutputList.Insert(it + 1, "&ITA" + fontsize + output.Substring(output.IndexOf("<i>") + 3, output.IndexOf("</i>") - output.IndexOf("<i>") - 3));
                                        OutputList.Insert(it + 2, "&FOS" + fontsize + output.Substring(output.IndexOf("</i>") + 4));
                                    }
                                }    
                            }

                            // 유니코드 문자
                            for (int uc = 0; uc < OutputList.Count; uc++)
                            {
                                while (OutputList[uc].Contains("<span class=\"korean-webfont\"") && OutputList[uc].Contains("</span>"))
                                {
                                    string output = OutputList[uc];
                                    OutputList.RemoveAt(uc);

                                    string fontsize = "015"; //default
                                    if (output.StartsWith("&FOS"))
                                        fontsize = output.Substring(4, 3);
                                    string text = output.Substring(output.IndexOf(">", output.IndexOf("<span class=\"korean-webfont\"")) + 1, output.IndexOf("</span>") - output.IndexOf(">", output.IndexOf("<span class=\"korean-webfont\"")) - 1);
                                    text = System.Net.WebUtility.HtmlDecode(text);

                                    OutputList.Insert(uc, output.Substring(0, output.IndexOf("<span class=\"korean-webfont\"")));
                                    OutputList.Insert(uc + 1, "&FOS" + fontsize + text);
                                    OutputList.Insert(uc + 2, "&FOS" + fontsize + output.Substring(output.IndexOf("</span>") + 7));
                                }
                            }

                            // 이미지
                            for (int im = 0; im < OutputList.Count; im++)
                            {
                                while (true)
                                {
                                    if (!OutputList[im].Contains("<img") || !OutputList[im].Contains("/>"))
                                        break;
                                    else if (OutputList[im].Contains("<img") && OutputList[im].Contains("/>"))
                                    {
                                        string output = OutputList[im];
                                        OutputList.RemoveAt(im);
                                        string fontsize = "015"; //default
                                        if (output.StartsWith("&FOS"))
                                            fontsize = output.Substring(4, 3);
                                        string source = output.Substring(output.IndexOf("src='") + 5, output.IndexOf("'", output.IndexOf("src='") + 5) - output.IndexOf("src='") - 5);
                                        OutputList.Insert(im, output.Substring(0, output.IndexOf("<img")));
                                        output = output.Substring(output.IndexOf("<img"));
                                        OutputList.Insert(im + 1, "&IMG" + fontsize + $"<{source}>");
                                        OutputList.Insert(im + 2, "&FOS" + fontsize + output.Substring(output.IndexOf("/>") + 2));
                                    }
                                }
                            }

                            Paragraph para3 = new Paragraph { Margin = new Thickness(5, 28, 0, 14), FontSize = 15 * FONTMAGNIFICATION,
                                                              FontFamily = new FontFamily(FONTFAMILY) };

                            // 의미 번호
                            if (1 < definitions.Count)
                            {
                                para3.Inlines.Add(new Run { Text = $"「{k + 1}」 ", Foreground = new SolidColorBrush(Windows.UI.Colors.Red) });
                            }

                            for (int o = 0; o < OutputList.Count(); o++)
                            {
                                if (OutputList[o].StartsWith("&FOS"))
                                {
                                    int fontsize = int.Parse(OutputList[o].Substring(4, 3));
                                    para3.Inlines.Add(new Run { Text = OutputList[o].Substring(7), FontSize = fontsize * FONTMAGNIFICATION });
                                }
                                else if (OutputList[o].StartsWith("&SUP"))
                                {
                                    int fontsize = int.Parse(OutputList[o].Substring(4, 3));
                                    para3.Inlines.Add(new Run { Text = NumberConvertor.ToSup(OutputList[o].Substring(7)),
                                                                FontSize = fontsize * FONTMAGNIFICATION, FontFamily = new FontFamily("Arial") });
                                }
                                else if (OutputList[o].StartsWith("&ITA"))
                                {
                                    int fontsize = int.Parse(OutputList[o].Substring(4, 3));
                                    para3.Inlines.Add(new Run { Text = OutputList[o].Substring(7), FontSize = fontsize * FONTMAGNIFICATION,
                                                                FontStyle = Windows.UI.Text.FontStyle.Italic });
                                }
                                else if (OutputList[o].StartsWith("&HLK"))
                                {
                                    int fontsize = int.Parse(OutputList[o].Substring(4, 3));

                                    Hyperlink link = new Hyperlink();
                                    link.Inlines.Add(new Run { Text = OutputList[o].Substring(OutputList[o].IndexOf(">") + 1),
                                                               FontSize = fontsize * FONTMAGNIFICATION });
                                    link.Inlines.Add(TargetCodeRun(OutputList[o].Substring(OutputList[o].IndexOf("<") + 1, OutputList[o].IndexOf(">") - OutputList[o].IndexOf("<") - 1)));
                                    link.Click += HandleHyperlinkClick;
                                    para3.Inlines.Add(link);
                                }
                                else if (OutputList[o].StartsWith("&IMG"))
                                {
                                    string source = OutputList[o].Substring(OutputList[o].IndexOf("<") + 1, OutputList[o].IndexOf(">") - OutputList[o].IndexOf("<") - 1);

                                    InlineUIContainer container = new InlineUIContainer();
                                    Image image = new Image();
                                    
                                    if (source.StartsWith("data:image"))
                                    {
                                        source = source.Substring(source.IndexOf("base64,") + 7);
                                        BitmapImage bitmap = ImageConvertor.Base64StringToBitmap(source);
                                        image.Source = bitmap;
                                        image.Width = bitmap.PixelWidth;
                                        image.Height = bitmap.PixelHeight;
                                        image.Margin = new Thickness(0, 3, 0, -3);

                                        container.Child = image;
                                        para3.Inlines.Add(container);
                                    }
                                }
                            }

                            // 동의어 관계
                            if (IsExampleVisible && definitions[k].lexicals != null)
                            {
                                List<LexicalItem> lexicals = definitions[k].lexicals;
                                bool hasSynonym = false;
                                for (int l = 0; l < lexicals.Count; l++)
                                {
                                    if(lexicals[l].type == "동의어")
                                    {
                                        hasSynonym = true;
                                        if(l != 0 && lexicals[l - 1].type == "동의어")
                                            para3.Inlines.Add(new Run { Text = ", " });
                                        else // 첫 단어
                                            para3.Inlines.Add(new Run { Text = " ≒ " });

                                        Hyperlink link = new Hyperlink();
                                        string word = lexicals[l].word, number = "";
                                        if (NumberConvertor.SplitWord(ref word, ref number))
                                        {
                                            link.Inlines.Add(new Run { Text = word });
                                            link.Inlines.Add(new Run { Text = NumberConvertor.ToSup(number), FontFamily = new FontFamily("Arial") });
                                        }
                                        else
                                            link.Inlines.Add(new Run { Text = lexicals[l].word });
                                        link.Inlines.Add(TargetCodeRun(lexicals[l].target_code));
                                        link.Click += HandleHyperlinkClick;
                                        para3.Inlines.Add(link);
                                    }
                                }
                                // 뜻풀이 뒤에 동의어를 붙였을 때만 마침표로 닫음 (뜻풀이는 이미 마침표로 끝남)
                                if (hasSynonym)
                                    para3.Inlines.Add(new Run { Text = "." });
                            }

                            // 학명
                            if (patterns[j].definitions[k].scientific_name != null)
                                para3.Inlines.Add(new Run { Text = $"  ({patterns[j].definitions[k].scientific_name})", FontSize = 15 * FONTMAGNIFICATION,
                                                            FontStyle = Windows.UI.Text.FontStyle.Italic });

                            rtb.Blocks.Add(para3);


                            // 예시
                            if (IsExampleVisible && definitions[k].examples != null)
                            {
                                List<string> examples = definitions[k].examples;
                                List<Paragraph> hiddenExamples = new List<Paragraph>();
                                for (int l = 0; l < examples.Count; l++)
                                {
                                    Paragraph para4 = new Paragraph { Margin = new Thickness(30, 7, 0, 7), FontSize = 14 * FONTMAGNIFICATION,
                                                                      FontFamily = new FontFamily(FONTFAMILY) };
                                    para4.Inlines.Add(new Run { Text = "· " + examples[l] });

                                    // 미리 보기 개수를 넘는 예문은 '더 보기'를 눌렀을 때만 표시
                                    if (l < EXAMPLE_PREVIEW_COUNT)
                                        rtb.Blocks.Add(para4);
                                    else
                                        hiddenExamples.Add(para4);
                                }

                                if (hiddenExamples.Count > 0)
                                    rtb.Blocks.Add(CreateExampleToggle(rtb, hiddenExamples));
                            }

                            // 단어 관계
                            if(IsExampleVisible && definitions[k].lexicals != null)
                            {
                                List<LexicalItem> lexicals = definitions[k].lexicals;

                                List<Paragraph> paras = new List<Paragraph>();
                                for (int l = 0; l < lexicals.Count; l++)
                                {
                                    if (lexicals[l].type == "동의어")
                                        continue;

                                    if (l != 0 && lexicals[l - 1].type == lexicals[l].type)
                                    {
                                        paras[paras.Count - 1].Inlines.Add(new Run { Text = ", " });

                                        Hyperlink link = new Hyperlink();
                                        string word = lexicals[l].word, number = "";
                                        if (NumberConvertor.SplitWord(ref word, ref number))
                                        {
                                            link.Inlines.Add(new Run { Text = word });
                                            link.Inlines.Add(new Run { Text = NumberConvertor.ToSup(number), FontFamily = new FontFamily("Arial") });
                                        }
                                        else
                                            link.Inlines.Add(new Run { Text = lexicals[l].word });
                                        link.Inlines.Add(TargetCodeRun(lexicals[l].target_code));
                                        link.Click += HandleHyperlinkClick;
                                        paras[paras.Count - 1].Inlines.Add(link);
                                    }
                                    else // 첫 단어
                                    {
                                        Paragraph para4 = new Paragraph { Margin = new Thickness(30, 16, 0, 4) , FontSize = 13 * FONTMAGNIFICATION,
                                                                          FontFamily = new FontFamily(FONTFAMILY) };

                                        para4.Inlines.Add(new Run { Text = $"「{lexicals[l].type}」 " });

                                        Hyperlink link = new Hyperlink();
                                        string word = lexicals[l].word, number = "";
                                        if (NumberConvertor.SplitWord(ref word, ref number))
                                        {
                                            link.Inlines.Add(new Run { Text = word });
                                            link.Inlines.Add(new Run { Text = NumberConvertor.ToSup(number), FontFamily = new FontFamily("Arial") });
                                        }
                                        else
                                            link.Inlines.Add(new Run { Text = lexicals[l].word });
                                        link.Inlines.Add(TargetCodeRun(lexicals[l].target_code));
                                        link.Click += HandleHyperlinkClick;
                                        para4.Inlines.Add(link);

                                        paras.Add(para4);
                                    }
                                }
                                
                                for (int l = 0; l < paras.Count; l++)
                                {
                                    paras[l].Inlines.Add(new Run { Text = " " });
                                    rtb.Blocks.Add(paras[l]);
                                }
                            }
                        }
                    }
                }

                // 규범 정보(norm)는 별도 카드(normRTB)로 표시

                return rtb;
            }
        }

        // 어원 RTB
        public RichTextBlock originRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock();

                if (origin != null)
                {
                    Paragraph title = new Paragraph { Margin = new Thickness(0, 15, 0, 25), FontSize = 18 * FONTMAGNIFICATION,
                                                      FontFamily = new FontFamily(FONTFAMILY) };
                    title.Inlines.Add(new InlineUIContainer { Child = CreateSectionIcon() });
                    title.Inlines.Add(new Run { Text = "어원" });
                    rtb.Blocks.Add(title);

                    Paragraph para = new Paragraph { Margin = new Thickness(0, 0, 0, 5), FontSize = 15 * FONTMAGNIFICATION,
                                                     FontFamily = new FontFamily(FONTFAMILY) };
                    para.Inlines.Add(new Run { Text = origin });
                    rtb.Blocks.Add(para);
                }

                return rtb;
            }
        }

        // 규범 정보 RTB (웹 사전의 '한 걸음 더')
        public RichTextBlock normRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock();

                if (norms != null && norms.Count > 0)
                {
                    Paragraph title = new Paragraph { Margin = new Thickness(0, 15, 0, 25), FontSize = 18 * FONTMAGNIFICATION,
                                                      FontFamily = new FontFamily(FONTFAMILY) };
                    title.Inlines.Add(new InlineUIContainer { Child = CreateSectionIcon() });
                    title.Inlines.Add(new Run { Text = "규범 정보" });
                    rtb.Blocks.Add(title);

                    foreach (string norm in norms)
                    {
                        // 글머리표 뒤 줄바꿈된 줄도 글머리표 다음 위치에서 시작하도록 내어쓰기
                        Paragraph para = new Paragraph { Margin = new Thickness(14, 0, 0, 8), TextIndent = -14, FontSize = 15 * FONTMAGNIFICATION,
                                                         FontFamily = new FontFamily(FONTFAMILY) };
                        para.Inlines.Add(new Run { Text = "·  " + norm });
                        rtb.Blocks.Add(para);
                    }
                }

                return rtb;
            }
        }

        // 관용구 속담 RTB
        public RichTextBlock relationRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock { HorizontalAlignment = HorizontalAlignment.Left };

                if (relations != null)
                {
                    Paragraph title = new Paragraph { Margin = new Thickness(0, 15, 0, 25), FontSize = 18 * FONTMAGNIFICATION,
                                                      FontFamily = new FontFamily(FONTFAMILY) };
                    title.Inlines.Add(new InlineUIContainer { Child = CreateSectionIcon() });
                    title.Inlines.Add(new Run { Text = "관용구/속담" });
                    rtb.Blocks.Add(title);

                    for (int i = 0; i < relations.Count; i++)
                    {
                        Paragraph para = new Paragraph { Margin = new Thickness(0, 15, 0, 15), FontSize = 15 * FONTMAGNIFICATION,
                                                         FontFamily = new FontFamily(FONTFAMILY) };

                        string type = "";
                        if (relations[i].type == ERelationType.idiom)
                            type = "관용구";
                        else if (relations[i].type == ERelationType.proverb)
                            type = "속담";

                        // 웹 사전처럼 테두리 네모 안 '관용구', '속담'
                        para.Inlines.Add(new InlineUIContainer { Child = CreateOutlinedLabel(type) });
                        Hyperlink link = new Hyperlink();
                        link.Inlines.Add(new Run { Text = relations[i].word });
                        link.Inlines.Add(TargetCodeRun(relations[i].target_code));
                        link.Click += HandleHyperlinkClick;
                        para.Inlines.Add(link);
                        para.Inlines.Add(new Run { Text = " " });
                        rtb.Blocks.Add(para);
                    }
                }

                return rtb;
            }
        }

        // 시작 화면 RTB
        public RichTextBlock homeRTB
        {
            get
            {
                RichTextBlock rtb = new RichTextBlock { HorizontalAlignment = HorizontalAlignment.Left };

                if (target_code == "-200")
                {
                    // 시작 화면인 경우

                    // 최근 검색
                    Paragraph subTitle1 = new Paragraph { FontFamily = new FontFamily(FONTFAMILY) };
                    subTitle1.Inlines.Add(new Run { Text = "최근 검색", FontSize = 20 * FONTMAGNIFICATION,
                                                    FontWeight = Windows.UI.Text.FontWeights.Bold });
                    subTitle1.Inlines.Add(new Run { Text = "   " });
                    Hyperlink linkClear = new Hyperlink();
                    linkClear.Inlines.Add(new Run { Text = "지우기", FontSize = 15 * FONTMAGNIFICATION,
                                                    Foreground = new SolidColorBrush(Colors.Red) });
                    linkClear.Click += RecentWordClear;
                    subTitle1.Inlines.Add(linkClear);
                    subTitle1.Inlines.Add(new Run { Text = " " });
                    rtb.Blocks.Add(subTitle1);

                    Paragraph recentSearch = new Paragraph { Margin = new Thickness(5, 15, 0, 15), FontSize = 15 * FONTMAGNIFICATION,
                                                             FontFamily = new FontFamily(FONTFAMILY) };

                    List<string> recentWords = RecentWordManager.GetWords();
                    for (int i = recentWords.Count - 1; 0 <= i; i--)
                    {
                        Hyperlink link = new Hyperlink();
                        link.Inlines.Add(new Run { Text = recentWords[i] });
                        link.Click += HandleRecentWordClick;
                        recentSearch.Inlines.Add(link);
                        if (i != 0)
                            recentSearch.Inlines.Add(new Run { Text = ", " });
                        else
                            recentSearch.Inlines.Add(new Run { Text = " " });
                    }
                    if (recentWords.Count == 0)
                    {
                        recentSearch.Inlines.Add(new Run { Text = "최근 검색어 없음.", Foreground = new SolidColorBrush(Colors.Gray) });
                    }
                    
                    rtb.Blocks.Add(recentSearch);

                    // 도움말 및 관련 링크
                    Paragraph subTitle2 = new Paragraph { Margin = new Thickness(0, 40, 0, 0), FontSize = 20 * FONTMAGNIFICATION,
                                                          FontFamily = new FontFamily(FONTFAMILY) };
                    subTitle2.Inlines.Add(new Run { Text = "도움말 및 관련 링크", FontWeight = Windows.UI.Text.FontWeights.Bold });
                    rtb.Blocks.Add(subTitle2);

                    // 웹 브라우저에서 열기
                    Paragraph pOpenWeb = new Paragraph { Margin = new Thickness(5, 15, 0, 15), FontSize = 15 * FONTMAGNIFICATION,
                                                         FontFamily = new FontFamily(FONTFAMILY) };
                    Hyperlink hOpenWeb = new Hyperlink { NavigateUri = new Uri("https://kdict.korean.go.kr/standard/") };
                    hOpenWeb.Inlines.Add(new Run { Text = "웹 브라우저에서 열기" });
                    pOpenWeb.Inlines.Add(hOpenWeb);
                    pOpenWeb.Inlines.Add(new Run { Text = " " });
                    rtb.Blocks.Add(pOpenWeb);

                    // 일러두기
                    Paragraph pInform = new Paragraph { Margin = new Thickness(5, 15, 0, 15), FontSize = 15 * FONTMAGNIFICATION,
                                                        FontFamily = new FontFamily(FONTFAMILY) };
                    Hyperlink hInform = new Hyperlink { NavigateUri = new Uri("https://kdict.korean.go.kr/standard/help/popup/entry.do") };
                    hInform.Inlines.Add(new Run { Text = "일러두기" });
                    pInform.Inlines.Add(hInform);
                    pInform.Inlines.Add(new Run { Text = " " });
                    rtb.Blocks.Add(pInform);

                    // 앱 도움말
                    Paragraph pHelp = new Paragraph { Margin = new Thickness(5, 15, 0, 15), FontSize = 15 * FONTMAGNIFICATION,
                                                      FontFamily = new FontFamily(FONTFAMILY) };
                    Hyperlink hHelp = new Hyperlink { NavigateUri = new Uri("https://costudio1122.blogspot.com/p/blog-page_76.html") };
                    hHelp.Inlines.Add(new Run { Text = "앱 도움말" });
                    pHelp.Inlines.Add(hHelp);
                    pHelp.Inlines.Add(new Run { Text = " " });
                    rtb.Blocks.Add(pHelp);
                }

                return rtb;
            }
        }


        // 활용과 활용의 발음 클래스
        public class ConjusItem
        {
            public string conjus;
            public List<string> conju_prons;
            public List<AbbreviationItem> abbreviations;
        }
        // 준말과 줄말의 발음 클래스
        public class AbbreviationItem
        {
            public string abbreviations;
            public List<string> abbreviation_prons;
        }
        // 관사와 하위 항목 클래스
        public class PosItem
        {
            public string pos;
            public List<PatternItem> patterns;
        }
        // 문형 정보와 하위 항목 클래스
        public class PatternItem
        {
            public List<string> pattern;
            public string grammar;
            public List<DefinitionItem> definitions;
        }
        // 정의와 예시 클래스
        public class DefinitionItem
        {
            public string cat;
            public List<string> sense_patterns;  // 뜻별 문형 (여러 개 가능)
            public List<string> sense_grammars;  // 뜻별 문법·참고 (여러 개 가능)
            public string definition;
            public string scientific_name;
            public List<string> examples;
            public List<LexicalItem> lexicals;
        }
        // 관용구 속담 클래스
        public class RelationItem
        {
            public string word;
            public ERelationType type;
            public string target_code;
        }
        // 어휘 관계 클래스
        public class OriginalLanguagePart
        {
            public string text;           // 원어 글자 (예: 沙果, Arbeit)
            public string language_type;  // 언어 (예: 한자, 독일어, 고유어)

            // 두 표기를 나란히 적을 때의 구분 기호 (API에서 language_type이 '/(병기)'로 옴)
            public bool IsAlternativeSeparator => language_type != null && language_type.Contains("병기");
        }

        public class LexicalItem
        {
            public string word;
            public string type;
            public string target_code;
        }

        private void RecentWordClear(Hyperlink sender, HyperlinkClickEventArgs args)
        {
            RecentWordManager.Clear();
            RaisePropertyChanged("homeRTB");
        }
    }

    // 관용구 속담 구분 열거형
    public enum ERelationType { idiom, proverb };

    // 활용과 활용의 발음 클래스
    public class Conjus_AbbreviationItem
    {
        public string strings { get; set; }
        public List<string> prons { get; set; }
    }

    public class WordDetailStaticPage
    {
        public static WordDetailItem GetHomepage(TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> handleHyperlinkClick,
                                                 TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> handleRecentWordClick)
        {
            WordDetailItem item = new WordDetailItem(handleHyperlinkClick, handleRecentWordClick)
            {
                target_code = "-200",
                wordname = "표준국어대사전",
                sup_no = 0,
                original_language = "",
            };
            item.poses = new List<WordDetailItem.PosItem>
            {
                new WordDetailItem.PosItem
                {
                    pos = "품사 없음",
                    patterns = new List<WordDetailItem.PatternItem>
                    {
                        new WordDetailItem.PatternItem
                        {
                            pattern = new List<string>(),
                            definitions = new List<WordDetailItem.DefinitionItem>
                            {
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "《표준국어대사전》(標準國語大辭典)은 표준어 규정, 한글 맞춤법 등의 어문 규정을 준수하여 국립국어원에서 발행하는 한국어 사전이다.",
                                    examples = new List<string>
                                    {
                                        "검색창에 단어를 검색하여 모르는 단어를 찾고, 뜻풀이를 확인할 수 있습니다."
                                    }
                                },
                            }
                        },
                    }
                },
            };
            return item;
        }
    }

    public static class WordDetailItemSample
    {
        public static WordDetailItem GetDetails(TypedEventHandler<Hyperlink, HyperlinkClickEventArgs> handleHyperlinkClick)
        {
            WordDetailItem item = new WordDetailItem(handleHyperlinkClick)
            {
                target_code = "707",
                wordname = "단어 이름",
                sup_no = 1,
                original_language = "<-원어",
                prons = new List<string> { "발음1", "발음2" },
            };
            item.conjus = new List<WordDetailItem.ConjusItem>
            {
                new WordDetailItem.ConjusItem
                {
                    conjus = "활용",
                    conju_prons = new List<string> { "활용 발음", "다른 발음" },
                    abbreviations = new List<WordDetailItem.AbbreviationItem>
                    {
                        new WordDetailItem.AbbreviationItem
                        {
                            abbreviations = "준말",
                            abbreviation_prons = new List<string> { "준말 발음" }
                        }
                    }
                },
                new WordDetailItem.ConjusItem
                {
                    conjus = "활용2",
                    conju_prons = new List<string> { "활용 발음2" }
                }
            };
            item.poses = new List<WordDetailItem.PosItem>
            {
                new WordDetailItem.PosItem
                {
                    pos = "관사",
                    patterns = new List<WordDetailItem.PatternItem>
                    {
                        new WordDetailItem.PatternItem
                        {
                            pattern = new List<string> { "문형", "문형" },
                            definitions = new List<WordDetailItem.DefinitionItem>
                            {
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "이 단어는 샘플 단어입니다.",
                                    sense_grammars = new List<string> { "정의 참고하는 말" },
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                },
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "이 단어는 샘플 단어입니다.",
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                }
                            }
                        },
                        new WordDetailItem.PatternItem
                        {
                            pattern = new List<string> { "문형" },
                            grammar = "문형에 적용되는 문법",
                            definitions = new List<WordDetailItem.DefinitionItem>
                            {
                                new WordDetailItem.DefinitionItem
                                {
                                    cat = "분야",
                                    definition = "이 단어는 샘플 단어입니다.",
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                },
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "이 단어는 샘플 단어입니다.",
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                }
                            }
                        }
                    }
                },
                new WordDetailItem.PosItem
                {
                    pos = "관사",
                    patterns = new List<WordDetailItem.PatternItem>
                    {
                        new WordDetailItem.PatternItem
                        {
                            pattern = new List<string> { "문형" },
                            definitions = new List<WordDetailItem.DefinitionItem>
                            {
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "이 단어는 샘플 단어입니다.",
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                },
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "이 단어는 샘플 단어입니다.",
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                }
                            }
                        },
                        new WordDetailItem.PatternItem
                        {
                            pattern = new List<string> { "문형", "문형" },
                            definitions = new List<WordDetailItem.DefinitionItem>
                            {
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "이 단어는 샘플 단어입니다.",
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                },
                                new WordDetailItem.DefinitionItem
                                {
                                    definition = "이 단어는 샘플 단어입니다.",
                                    examples = new List<string>
                                    {
                                        "이런 예시도 있어요.", "저런 예시도 있어요."
                                    }
                                }
                            }
                        }
                    }
                }
            };
            return item;
        }
    }
}
