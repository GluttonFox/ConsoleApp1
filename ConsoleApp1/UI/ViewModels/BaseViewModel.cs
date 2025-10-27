using UI.Core;

namespace UI.ViewModels
{
    /// <summary>
    /// 视图模型基类
    /// 所有ViewModel的抽象基类，提供通用的数据源访问和刷新接口
    /// </summary>
    public abstract class BaseViewModel
    {
        /// <summary>
        /// UI数据源接口
        /// 用于从后端服务层获取数据
        /// </summary>
        protected readonly IUIDataSource DataSource;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dataSource">UI数据源接口实例</param>
        protected BaseViewModel(IUIDataSource dataSource)
        {
            DataSource = dataSource;
        }

        /// <summary>
        /// 刷新数据
        /// 从数据源获取最新数据并更新ViewModel
        /// </summary>
        public abstract void Refresh();
    }
}
