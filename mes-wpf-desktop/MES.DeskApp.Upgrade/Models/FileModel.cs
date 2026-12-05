using Prism.Mvvm;

namespace MES.DeskApp.Upgrade.Models
{
    /// <summary>
    /// 文件更新实体
    /// </summary>
    public class FileModel : BindableBase
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 文件名称
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 更新完成之后，需要做本地缓存的更新
        /// </summary>
        public string FileMd5 { get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        public int FileLength { get; set; }

        private long completedLen;
        /// <summary>
        /// 已下载字节
        /// </summary>
        public long CompletedLen
        {
            get => completedLen;
            set => SetProperty(ref completedLen, value);
        }

        private string state;
        /// <summary>
        /// 下载结束时，有异常显示异常，没有异常显示完成
        /// </summary>
        public string State
        {
            get => state;
            set => SetProperty(ref state, value);
        }

        private double progress;
        /// <summary>
        /// 下载进度
        /// </summary>
        public double Progress
        {
            get => progress;
            set => SetProperty(ref progress, value);
        }

        private string errorMessage;
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage
        {
            get => errorMessage;
            set => SetProperty(ref errorMessage, value);
        }

        private bool hasError;
        /// <summary>
        /// 是否有错
        /// </summary>
        public bool HasError
        {
            get => hasError;
            set => SetProperty(ref hasError, value);
        }

        private bool hasCompleted;
        /// <summary>
        /// 是否完成
        /// </summary>
        public bool HasCompleted
        {
            get => hasCompleted;
            set => SetProperty(ref hasCompleted, value);
        }

        private string stateColor;
        /// <summary>
        /// 状态颜色
        /// </summary>
        public string StateColor
        {
            get => stateColor;
            set => SetProperty(ref stateColor, value);
        }
    }
}
