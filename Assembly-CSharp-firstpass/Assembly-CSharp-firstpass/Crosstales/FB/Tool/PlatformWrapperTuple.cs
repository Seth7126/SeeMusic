using System;
using Crosstales.Common.Model.Enum;
using Crosstales.FB.Wrapper;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Crosstales.FB.Tool
{
	// Token: 0x02000078 RID: 120
	[Serializable]
	public class PlatformWrapperTuple : Object
	{
		// Token: 0x0600076B RID: 1899 RVA: 0x000248C4 File Offset: 0x00022AC4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlatformWrapperTuple()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlatformWrapperTuple>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformWrapperTuple.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00024910 File Offset: 0x00022B10
		// Note: this type is marked as 'beforefieldinit'.
		static PlatformWrapperTuple()
		{
			Il2CppClassPointerStore<PlatformWrapperTuple>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Tool", "PlatformWrapperTuple");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformWrapperTuple>.NativeClassPtr);
			PlatformWrapperTuple.NativeFieldInfoPtr_Platform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformWrapperTuple>.NativeClassPtr, "Platform");
			PlatformWrapperTuple.NativeFieldInfoPtr_CustomWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformWrapperTuple>.NativeClassPtr, "CustomWrapper");
			PlatformWrapperTuple.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformWrapperTuple>.NativeClassPtr, 100664108);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000027A0 File Offset: 0x000009A0
		public PlatformWrapperTuple(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002497C File Offset: 0x00022B7C
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x000249A4 File Offset: 0x00022BA4
		public unsafe Platform Platform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapperTuple.NativeFieldInfoPtr_Platform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapperTuple.NativeFieldInfoPtr_Platform)) = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x000249C8 File Offset: 0x00022BC8
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x000249FC File Offset: 0x00022BFC
		public unsafe BaseCustomFileBrowser CustomWrapper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapperTuple.NativeFieldInfoPtr_CustomWrapper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseCustomFileBrowser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapperTuple.NativeFieldInfoPtr_CustomWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeFieldInfoPtr_Platform;

		// Token: 0x04000545 RID: 1349
		private static readonly IntPtr NativeFieldInfoPtr_CustomWrapper;

		// Token: 0x04000546 RID: 1350
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
