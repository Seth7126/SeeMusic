using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200052A RID: 1322
	public sealed class ErrorWrapper : Object
	{
		// Token: 0x06004169 RID: 16745 RVA: 0x00163519 File Offset: 0x00161719
		// Note: this type is marked as 'beforefieldinit'.
		static ErrorWrapper()
		{
			Il2CppClassPointerStore<ErrorWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "ErrorWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrorWrapper>.NativeClassPtr);
			ErrorWrapper.NativeFieldInfoPtr_m_ErrorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorWrapper>.NativeClassPtr, "m_ErrorCode");
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x0000215C File Offset: 0x0000035C
		public ErrorWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x0600416B RID: 16747 RVA: 0x00163554 File Offset: 0x00161754
		// (set) Token: 0x0600416C RID: 16748 RVA: 0x0016357C File Offset: 0x0016177C
		public unsafe int m_ErrorCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorWrapper.NativeFieldInfoPtr_m_ErrorCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorWrapper.NativeFieldInfoPtr_m_ErrorCode)) = value;
			}
		}

		// Token: 0x040036BF RID: 14015
		private static readonly IntPtr NativeFieldInfoPtr_m_ErrorCode;
	}
}
