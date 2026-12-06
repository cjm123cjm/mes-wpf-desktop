using SqlSugar;

namespace MES.Service.Entities
{
    [SugarTable("upgrade_info")]
    public class UpgradeInfo
    {
        [SugarColumn(ColumnName = "FileId", IsPrimaryKey = true, IsIdentity = true)]
        public int FileId { get; set; }

        /// <summary>
        /// 文件名称
        /// </summary>
        public string FileName { get; set; } = null!;

        /// <summary>
        /// 文件MD5值
        /// </summary>
        public string FileMD5 { get; set; } = null!;

        /// <summary>
        /// 文件路径
        /// </summary>
        public string FilePath { get; set; } = null!;

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime UploadTime { get; set; }

        /// <summary>
        /// 文件状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        public int Length { get; set; }
    }
}
