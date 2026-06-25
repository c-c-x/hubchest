using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Business.Data
{
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// 通用实体类
    /// </summary>
    public abstract class BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Comment("主键")]
        public virtual long Id { get; set; }

        [Comment("软删除")]
        public virtual bool IsDeleted { get; set; } = false; 

        [Comment("创建时间")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual DateTime? CreateTime { get; set; }
        
        [Comment("更新时间")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual DateTime? UpdateTime { get; set; }

        [Comment("创建人")]
        public virtual long? CreateBy { get; set; }
        
        [Comment("更新人")]
        public virtual long? UpdateBy { get; set; }
        
    }
}