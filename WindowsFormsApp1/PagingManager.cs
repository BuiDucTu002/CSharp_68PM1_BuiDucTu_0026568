using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class PagingManager
    {
        private readonly ListView _listView;
        private readonly TextBox _searchBox;
        private readonly Panel _hostPanel; // where to add paging buttons if created
        private readonly Func<string, int, int, DataTable> _dataQuery; // (search, offset, pageSize)
        private readonly Func<string, int> _countQuery; // (search) -> total
        private readonly int _pageSize;

        private Button _btnFirst, _btnPrev, _btnNext, _btnLast;
        private Label _lblPage;
        private string _labelFormat;
        private int _currentPage = 1;
        private int _totalRows = 0;
        private int _totalPages = 1;

        public PagingManager(ListView listView, TextBox searchBox, Panel hostPanel,
            Func<string, int, int, DataTable> dataQuery,
            Func<string, int> countQuery,
            int pageSize = 10,
            Button btnFirst = null, Button btnPrev = null, Button btnNext = null, Button btnLast = null, Label lblPage = null,
            string labelFormat = null)
        {
            _listView = listView ?? throw new ArgumentNullException(nameof(listView));
            _searchBox = searchBox; // may be null
            _hostPanel = hostPanel;
            _dataQuery = dataQuery ?? throw new ArgumentNullException(nameof(dataQuery));
            _countQuery = countQuery ?? throw new ArgumentNullException(nameof(countQuery));
            _pageSize = pageSize;

            _btnFirst = btnFirst;
            _btnPrev = btnPrev;
            _btnNext = btnNext;
            _btnLast = btnLast;
            _lblPage = lblPage;
            _labelFormat = string.IsNullOrEmpty(labelFormat) ? "Trang {0}/{1} | Tổng: {2} bản ghi" : labelFormat;
        }

        public void Initialize()
        {
            // ensure listview configured
            _listView.View = View.Details;
            _listView.FullRowSelect = true;

            EnsureControls();

            if (_searchBox != null)
                _searchBox.TextChanged += (s, e) => { _currentPage = 1; LoadPage(_currentPage); };

            _btnFirst.Click += (s, e) => { _currentPage = 1; LoadPage(_currentPage); };
            _btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; LoadPage(_currentPage); } };
            _btnNext.Click += (s, e) => { if (_currentPage < _totalPages) { _currentPage++; LoadPage(_currentPage); } };
            _btnLast.Click += (s, e) => { _currentPage = _totalPages > 0 ? _totalPages : 1; LoadPage(_currentPage); };

            LoadPage(1);
        }

        private void EnsureControls()
        {
            // create controls if not provided
            if (_lblPage == null)
            {
                _lblPage = new Label { AutoSize = true };
                if (_hostPanel != null)
                    _hostPanel.Controls.Add(_lblPage);
            }

            if (_btnFirst == null)
            {
                _btnFirst = new Button { Text = "<<", Width = 40 };
                PositionControl(_btnFirst, 0);
            }
            if (_btnPrev == null)
            {
                _btnPrev = new Button { Text = "<", Width = 40 };
                PositionControl(_btnPrev, 1);
            }
            if (_btnNext == null)
            {
                _btnNext = new Button { Text = ">", Width = 40 };
                PositionControl(_btnNext, 2);
            }
            if (_btnLast == null)
            {
                _btnLast = new Button { Text = ">>", Width = 40 };
                PositionControl(_btnLast, 3);
            }
        }

        private void PositionControl(Control c, int slot)
        {
            if (_hostPanel != null)
            {
                // position relative to listview
                int y = _listView.Bottom + 5;
                int left = _listView.Left + slot * 50;
                c.Location = new Point(left, y);
                _hostPanel.Controls.Add(c);
            }
            else
            {
                // add to listview's parent
                var parent = _listView.Parent;
                if (parent != null)
                {
                    int y = _listView.Bottom + 5;
                    int left = _listView.Left + slot * 50;
                    c.Location = new Point(left, y);
                    parent.Controls.Add(c);
                }
            }
        }

        private void LoadPage(int page)
        {
            string search = _searchBox?.Text.Trim() ?? string.Empty;
            try
            {
                _totalRows = _countQuery(search);
                _totalPages = (_totalRows + _pageSize - 1) / _pageSize;
                if (_totalPages == 0) _totalPages = 1;
                if (page < 1) page = 1;
                if (page > _totalPages) page = _totalPages;
                _currentPage = page;

                int offset = (page - 1) * _pageSize;
                var dt = _dataQuery(search, offset, _pageSize);

                _listView.Items.Clear();
                foreach (DataRow r in dt.Rows)
                {
                    var lvi = new ListViewItem(Convert.ToString(r[0]));
                    for (int i = 1; i < dt.Columns.Count; i++)
                    {
                        lvi.SubItems.Add(Convert.ToString(r[i]));
                    }
                    _listView.Items.Add(lvi);
                }

                if (_lblPage != null)
                    _lblPage.Text = string.Format(_labelFormat ?? "Trang {0}/{1} | Tổng: {2} bản ghi", _currentPage, _totalPages, _totalRows);

                _btnFirst.Enabled = _currentPage > 1;
                _btnPrev.Enabled = _currentPage > 1;
                _btnNext.Enabled = _currentPage < _totalPages;
                _btnLast.Enabled = _currentPage < _totalPages;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phân trang:\n" + ex.ToString());
            }
        }

        public void Refresh() => LoadPage(_currentPage);

        // Allow applying external controls after construction
        public void ApplyExternalControls(Button btnFirst, Button btnPrev, Button btnNext, Button btnLast, Label lblPage, string labelFormat = null)
        {
            // detach previous handlers (best-effort)
            try { if (_btnFirst != null) _btnFirst.Click -= (s, e) => { _currentPage = 1; LoadPage(_currentPage); }; } catch { }
            // assign
            _btnFirst = btnFirst ?? _btnFirst;
            _btnPrev = btnPrev ?? _btnPrev;
            _btnNext = btnNext ?? _btnNext;
            _btnLast = btnLast ?? _btnLast;
            _lblPage = lblPage ?? _lblPage;
            if (!string.IsNullOrEmpty(labelFormat)) _labelFormat = labelFormat;

            // wire events
            if (_btnFirst != null) _btnFirst.Click += (s, e) => { _currentPage = 1; LoadPage(_currentPage); };
            if (_btnPrev != null) _btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; LoadPage(_currentPage); } };
            if (_btnNext != null) _btnNext.Click += (s, e) => { if (_currentPage < _totalPages) { _currentPage++; LoadPage(_currentPage); } };
            if (_btnLast != null) _btnLast.Click += (s, e) => { _currentPage = _totalPages > 0 ? _totalPages : 1; LoadPage(_currentPage); };

            // update display
            LoadPage(_currentPage);
        }
    }
}
