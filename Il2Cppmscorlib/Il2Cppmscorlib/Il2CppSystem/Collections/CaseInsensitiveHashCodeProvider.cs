using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006CF RID: 1743
	[Serializable]
	public class CaseInsensitiveHashCodeProvider : Object
	{
		// Token: 0x06005434 RID: 21556 RVA: 0x001C5DF8 File Offset: 0x001C3FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356595, XrefRangeEnd = 1356602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaseInsensitiveHashCodeProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005435 RID: 21557 RVA: 0x001C5E44 File Offset: 0x001C4044
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1356611, RefRangeEnd = 1356613, XrefRangeStart = 1356602, XrefRangeEnd = 1356611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaseInsensitiveHashCodeProvider(CultureInfo culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr__ctor_Public_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x06005436 RID: 21558 RVA: 0x001C5EA8 File Offset: 0x001C40A8
		public unsafe static CaseInsensitiveHashCodeProvider Default
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1356622, RefRangeEnd = 1356624, XrefRangeStart = 1356613, XrefRangeEnd = 1356622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr_get_Default_Public_Static_get_CaseInsensitiveHashCodeProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaseInsensitiveHashCodeProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x001C5EF0 File Offset: 0x001C40F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356624, XrefRangeEnd = 1356633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetHashCode(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005438 RID: 21560 RVA: 0x001C5F58 File Offset: 0x001C4158
		// Note: this type is marked as 'beforefieldinit'.
		static CaseInsensitiveHashCodeProvider()
		{
			Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "CaseInsensitiveHashCodeProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr);
			CaseInsensitiveHashCodeProvider.NativeFieldInfoPtr__compareInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr, "_compareInfo");
			CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr, 100674478);
			CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr__ctor_Public_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr, 100674479);
			CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr_get_Default_Public_Static_get_CaseInsensitiveHashCodeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr, 100674480);
			CaseInsensitiveHashCodeProvider.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaseInsensitiveHashCodeProvider>.NativeClassPtr, 100674481);
		}

		// Token: 0x06005439 RID: 21561 RVA: 0x0000215C File Offset: 0x0000035C
		public CaseInsensitiveHashCodeProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x0600543A RID: 21562 RVA: 0x001C5FEC File Offset: 0x001C41EC
		// (set) Token: 0x0600543B RID: 21563 RVA: 0x001C6020 File Offset: 0x001C4220
		public unsafe CompareInfo _compareInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaseInsensitiveHashCodeProvider.NativeFieldInfoPtr__compareInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaseInsensitiveHashCodeProvider.NativeFieldInfoPtr__compareInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004728 RID: 18216
		private static readonly IntPtr NativeFieldInfoPtr__compareInfo;

		// Token: 0x04004729 RID: 18217
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400472A RID: 18218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CultureInfo_0;

		// Token: 0x0400472B RID: 18219
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Public_Static_get_CaseInsensitiveHashCodeProvider_0;

		// Token: 0x0400472C RID: 18220
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0;
	}
}
