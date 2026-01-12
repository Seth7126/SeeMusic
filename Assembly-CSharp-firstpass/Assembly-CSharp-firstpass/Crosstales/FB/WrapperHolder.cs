using System;
using Crosstales.FB.Wrapper;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Crosstales.FB
{
	// Token: 0x0200005F RID: 95
	public class WrapperHolder : Object
	{
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001AA0C File Offset: 0x00018C0C
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0001AA64 File Offset: 0x00018C64
		public unsafe IFileBrowser PlatformWrapper
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WrapperHolder.NativeMethodInfoPtr_get_PlatformWrapper_Public_get_IFileBrowser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFileBrowser>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WrapperHolder.NativeMethodInfoPtr_set_PlatformWrapper_Private_set_Void_IFileBrowser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001AAC0 File Offset: 0x00018CC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1034856, RefRangeEnd = 1034859, XrefRangeStart = 1034796, XrefRangeEnd = 1034856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WrapperHolder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WrapperHolder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WrapperHolder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001AB0C File Offset: 0x00018D0C
		// Note: this type is marked as 'beforefieldinit'.
		static WrapperHolder()
		{
			Il2CppClassPointerStore<WrapperHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB", "WrapperHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WrapperHolder>.NativeClassPtr);
			WrapperHolder.NativeFieldInfoPtr_field_Private_IFileBrowser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WrapperHolder>.NativeClassPtr, "<PlatformWrapper>k__BackingField");
			WrapperHolder.NativeMethodInfoPtr_get_PlatformWrapper_Public_get_IFileBrowser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WrapperHolder>.NativeClassPtr, 100663893);
			WrapperHolder.NativeMethodInfoPtr_set_PlatformWrapper_Private_set_Void_IFileBrowser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WrapperHolder>.NativeClassPtr, 100663894);
			WrapperHolder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WrapperHolder>.NativeClassPtr, 100663895);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000027A0 File Offset: 0x000009A0
		public WrapperHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0001AB8C File Offset: 0x00018D8C
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001ABC0 File Offset: 0x00018DC0
		public unsafe IFileBrowser field_Private_IFileBrowser_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WrapperHolder.NativeFieldInfoPtr_field_Private_IFileBrowser_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFileBrowser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WrapperHolder.NativeFieldInfoPtr_field_Private_IFileBrowser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IFileBrowser_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformWrapper_Public_get_IFileBrowser_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_set_PlatformWrapper_Private_set_Void_IFileBrowser_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
