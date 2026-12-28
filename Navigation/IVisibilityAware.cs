namespace Dreamine.MVVM.Interfaces
{
    /// <summary>
    /// \if KO
    /// <para>호스트가 화면의 표시 상태 변화를 알리는 계약입니다.</para>
    /// \endif
    /// \if EN
    /// <para>Receives screen visibility changes from the host.</para>
    /// \endif
    /// </summary>
    public interface IVisibilityAware
    {
        /// <summary>
        /// \if KO
        /// <para>호스트가 화면을 표시할 때 호출합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Called when the host shows the screen.</para>
        /// \endif
        /// </summary>
        void OnShown();
        /// <summary>
        /// \if KO
        /// <para>호스트가 화면을 숨길 때 호출합니다. 이후 다시 표시할 수 있습니다.</para>
        /// \endif
        /// \if EN
        /// <para>Called when the host hides the screen. The screen may be shown again.</para>
        /// \endif
        /// </summary>
        void OnHidden();
    }
}
