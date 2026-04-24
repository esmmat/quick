using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using QzUI.Common;

namespace QzUI
{
    public class ProjectItem : ViewModelBase
    {
        private string _displayName;
        public string DisplayName
        {
            get { return _displayName; }
            set { SetProperty(ref _displayName, value); }
        }

        private string _id;
        public string Id
        {
            get { return _id; }
            set { SetProperty(ref _id, value); }
        }

        private IconPresenterType _iconType = IconPresenterType.Glyph;
        public IconPresenterType IconType
        {
            get { return _iconType; }
            set { SetProperty(ref _iconType, value); }
        }

        private string _iconPath;
        public string IconPath
        {
            get { return _iconPath; }
            set { SetProperty(ref _iconPath, value); }
        }

        private string _iconGlyph;
        public string IconGlyph
        {
            get { return _iconGlyph; }
            set { SetProperty(ref _iconGlyph, value); }
        }

        private string _unicodeGlyph;
        public string UnicodeGlyph
        {
            get { return _unicodeGlyph; }
            set { SetProperty(ref _unicodeGlyph, value); }
        }

        private ImageSource _iconSource;
        public ImageSource IconSource
        {
            get { return _iconSource; }
            set { SetProperty(ref _iconSource, value); }
        }

        private Geometry _iconVectorData;
        public Geometry IconVectorData
        {
            get { return _iconVectorData; }
            set { SetProperty(ref _iconVectorData, value); }
        }

        private Brush _iconColor;
        public Brush IconColor
        {
            get { return _iconColor; }
            set { SetProperty(ref _iconColor, value); }
        }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set { SetProperty(ref _isExpanded, value); }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get { return _isSelected; }
            set { SetProperty(ref _isSelected, value); }
        }

        private int _treeLevel;
        public int TreeLevel
        {
            get { return _treeLevel; }
            set { SetProperty(ref _treeLevel, value); }
        }

        private bool _isProjectGroup;
        public bool IsProjectGroup
        {
            get { return _isProjectGroup; }
            set { SetProperty(ref _isProjectGroup, value); }
        }

        private string _toolTip;
        public string ToolTip
        {
            get { return _toolTip; }
            set { SetProperty(ref _toolTip, value); }
        }

        private ICommand _refreshCommand;
        public ICommand RefreshCommand
        {
            get { return this._refreshCommand; }
            set { this.SetProperty(ref this._refreshCommand, value); }
        }

        public ObservableCollection<ProjectItem> Subprojects { get; } = new ObservableCollection<ProjectItem>();

        public void SetTreeLevel(int level)
        {
            this.TreeLevel = level;
            foreach (ProjectItem subproject in this.Subprojects)
            {
                subproject.SetTreeLevel(level + 1);
            }
        }
    }
}
