using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Crosstales.FB
{
	// Token: 0x0200005B RID: 91
	public sealed class ExtensionFilter : ValueType
	{
		// Token: 0x0600055E RID: 1374 RVA: 0x0001A62C File Offset: 0x0001882C
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExtensionFilter(string filterName, Il2CppStringArray filterExtensions = null)
		{
			if (filterExtensions == null)
			{
				filterExtensions = new Il2CppStringArray(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filterName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filterExtensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionFilter.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0001A6C0 File Offset: 0x000188C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034749, XrefRangeEnd = 1034787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionFilter.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001A710 File Offset: 0x00018910
		public ExtensionFilter(string filterName, params string[] filterExtensions)
			: this(filterName, new Il2CppStringArray(filterExtensions))
		{
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001A728 File Offset: 0x00018928
		// Note: this type is marked as 'beforefieldinit'.
		static ExtensionFilter()
		{
			Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB", "ExtensionFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr);
			ExtensionFilter.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr, "Name");
			ExtensionFilter.NativeFieldInfoPtr_Extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr, "Extensions");
			ExtensionFilter.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr, 100663888);
			ExtensionFilter.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr, 100663889);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00002827 File Offset: 0x00000A27
		public ExtensionFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001A7A8 File Offset: 0x000189A8
		public ExtensionFilter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionFilter>.NativeClassPtr))
		{
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001A7BC File Offset: 0x000189BC
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001A7E5 File Offset: 0x000189E5
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionFilter.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionFilter.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001A80C File Offset: 0x00018A0C
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0001A840 File Offset: 0x00018A40
		public unsafe Il2CppStringArray Extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionFilter.NativeFieldInfoPtr_Extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionFilter.NativeFieldInfoPtr_Extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeFieldInfoPtr_Extensions;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
