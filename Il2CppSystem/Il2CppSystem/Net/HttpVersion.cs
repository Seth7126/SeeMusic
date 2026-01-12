using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x02000172 RID: 370
	public class HttpVersion : Object
	{
		// Token: 0x0600153B RID: 5435 RVA: 0x0006E3D4 File Offset: 0x0006C5D4
		// Note: this type is marked as 'beforefieldinit'.
		static HttpVersion()
		{
			Il2CppClassPointerStore<HttpVersion>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HttpVersion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpVersion>.NativeClassPtr);
			HttpVersion.NativeFieldInfoPtr_Unknown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpVersion>.NativeClassPtr, "Unknown");
			HttpVersion.NativeFieldInfoPtr_Version10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpVersion>.NativeClassPtr, "Version10");
			HttpVersion.NativeFieldInfoPtr_Version11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpVersion>.NativeClassPtr, "Version11");
			HttpVersion.NativeFieldInfoPtr_Version20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpVersion>.NativeClassPtr, "Version20");
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0000257C File Offset: 0x0000077C
		public HttpVersion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x0006E454 File Offset: 0x0006C654
		// (set) Token: 0x0600153E RID: 5438 RVA: 0x0006E47F File Offset: 0x0006C67F
		public unsafe static Version Unknown
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpVersion.NativeFieldInfoPtr_Unknown, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpVersion.NativeFieldInfoPtr_Unknown, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x0006E494 File Offset: 0x0006C694
		// (set) Token: 0x06001540 RID: 5440 RVA: 0x0006E4BF File Offset: 0x0006C6BF
		public unsafe static Version Version10
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpVersion.NativeFieldInfoPtr_Version10, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpVersion.NativeFieldInfoPtr_Version10, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x0006E4D4 File Offset: 0x0006C6D4
		// (set) Token: 0x06001542 RID: 5442 RVA: 0x0006E4FF File Offset: 0x0006C6FF
		public unsafe static Version Version11
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpVersion.NativeFieldInfoPtr_Version11, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpVersion.NativeFieldInfoPtr_Version11, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x0006E514 File Offset: 0x0006C714
		// (set) Token: 0x06001544 RID: 5444 RVA: 0x0006E53F File Offset: 0x0006C73F
		public unsafe static Version Version20
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpVersion.NativeFieldInfoPtr_Version20, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpVersion.NativeFieldInfoPtr_Version20, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001182 RID: 4482
		private static readonly IntPtr NativeFieldInfoPtr_Unknown;

		// Token: 0x04001183 RID: 4483
		private static readonly IntPtr NativeFieldInfoPtr_Version10;

		// Token: 0x04001184 RID: 4484
		private static readonly IntPtr NativeFieldInfoPtr_Version11;

		// Token: 0x04001185 RID: 4485
		private static readonly IntPtr NativeFieldInfoPtr_Version20;
	}
}
