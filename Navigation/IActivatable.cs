namespace Dreamine.MVVM.Interfaces
{
    /// <summary>
    /// \if KO
    /// <para>활성 상태가 바뀔 때 호스트가 호출하는 계약입니다.</para>
    /// \endif
    /// \if EN
    /// <para>Receives activation changes from the host.</para>
    /// \endif
    /// </summary>
    public interface IActivatable
    {
        /// <summary>
        /// \if KO
        /// <para>화면이 활성화될 때 필요한 작업을 시작하거나 재개합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Starts or resumes work when the host activates the screen.</para>
        /// \endif
        /// </summary>
        void Activate();
        /// <summary>
        /// \if KO
        /// <para>다시 활성화할 수 있도록 현재 작업을 일시 중지합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Pauses work while the screen is inactive. The host may reactivate it.</para>
        /// \endif
        /// </summary>
        void Deactivate();
    }
}
