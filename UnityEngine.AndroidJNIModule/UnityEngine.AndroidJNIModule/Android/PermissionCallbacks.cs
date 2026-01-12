using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Android
{
	// Token: 0x02000055 RID: 85
	public class PermissionCallbacks : AndroidJavaProxy
	{
		// Token: 0x06000243 RID: 579 RVA: 0x0000D824 File Offset: 0x0000BA24
		// Note: this type is marked as 'beforefieldinit'.
		static PermissionCallbacks()
		{
			Il2CppClassPointerStore<PermissionCallbacks>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AndroidJNIModule.dll", "UnityEngine.Android", "PermissionCallbacks");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PermissionCallbacks>.NativeClassPtr);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000025FC File Offset: 0x000007FC
		public PermissionCallbacks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void add_PermissionGranted(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void remove_PermissionGranted(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void add_PermissionDenied(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void remove_PermissionDenied(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void add_PermissionDeniedAndDontAskAgain(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void remove_PermissionDeniedAndDontAskAgain(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void onPermissionGranted(string permissionName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void onPermissionDenied(string permissionName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void onPermissionDeniedAndDontAskAgain(string permissionName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
