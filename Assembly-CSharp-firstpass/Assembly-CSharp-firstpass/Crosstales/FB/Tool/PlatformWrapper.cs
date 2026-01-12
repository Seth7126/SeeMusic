using System;
using Crosstales.FB.Wrapper;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Crosstales.FB.Tool
{
	// Token: 0x02000077 RID: 119
	public class PlatformWrapper : MonoBehaviour
	{
		// Token: 0x0600075F RID: 1887 RVA: 0x0002463C File Offset: 0x0002283C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035942, XrefRangeEnd = 1035999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformWrapper.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00024680 File Offset: 0x00022880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035999, XrefRangeEnd = 1036000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlatformWrapper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformWrapper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000246CC File Offset: 0x000228CC
		// Note: this type is marked as 'beforefieldinit'.
		static PlatformWrapper()
		{
			Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Tool", "PlatformWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr);
			PlatformWrapper.NativeFieldInfoPtr_Configuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr, "Configuration");
			PlatformWrapper.NativeFieldInfoPtr_DefaultWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr, "DefaultWrapper");
			PlatformWrapper.NativeFieldInfoPtr_SetAsChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr, "SetAsChild");
			PlatformWrapper.NativeFieldInfoPtr_UseDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr, "UseDefault");
			PlatformWrapper.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr, 100664106);
			PlatformWrapper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformWrapper>.NativeClassPtr, 100664107);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00002F80 File Offset: 0x00001180
		public PlatformWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00024774 File Offset: 0x00022974
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x000247A8 File Offset: 0x000229A8
		public unsafe Il2CppReferenceArray<PlatformWrapperTuple> Configuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_Configuration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PlatformWrapperTuple>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_Configuration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x000247D0 File Offset: 0x000229D0
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x00024804 File Offset: 0x00022A04
		public unsafe BaseCustomFileBrowser DefaultWrapper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_DefaultWrapper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseCustomFileBrowser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_DefaultWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0002482C File Offset: 0x00022A2C
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x00024854 File Offset: 0x00022A54
		public unsafe bool SetAsChild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_SetAsChild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_SetAsChild)) = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00024878 File Offset: 0x00022A78
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x000248A0 File Offset: 0x00022AA0
		public unsafe bool UseDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_UseDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformWrapper.NativeFieldInfoPtr_UseDefault)) = value;
			}
		}

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeFieldInfoPtr_Configuration;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeFieldInfoPtr_DefaultWrapper;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeFieldInfoPtr_SetAsChild;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeFieldInfoPtr_UseDefault;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
