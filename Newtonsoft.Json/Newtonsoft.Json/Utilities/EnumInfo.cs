using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000075 RID: 117
	public class EnumInfo : Object
	{
		// Token: 0x060005F6 RID: 1526 RVA: 0x00021BD4 File Offset: 0x0001FDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884958, XrefRangeEnd = 884962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnumInfo(bool isFlags, Il2CppStructArray<ulong> values, Il2CppStringArray names, Il2CppStringArray resolvedNames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(names);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resolvedNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumInfo.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Il2CppStructArray_1_UInt64_Il2CppStringArray_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00021C7C File Offset: 0x0001FE7C
		// Note: this type is marked as 'beforefieldinit'.
		static EnumInfo()
		{
			Il2CppClassPointerStore<EnumInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "EnumInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumInfo>.NativeClassPtr);
			EnumInfo.NativeFieldInfoPtr_IsFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumInfo>.NativeClassPtr, "IsFlags");
			EnumInfo.NativeFieldInfoPtr_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumInfo>.NativeClassPtr, "Values");
			EnumInfo.NativeFieldInfoPtr_Names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumInfo>.NativeClassPtr, "Names");
			EnumInfo.NativeFieldInfoPtr_ResolvedNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumInfo>.NativeClassPtr, "ResolvedNames");
			EnumInfo.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Il2CppStructArray_1_UInt64_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumInfo>.NativeClassPtr, 100664053);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00002B3B File Offset: 0x00000D3B
		public EnumInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00021D10 File Offset: 0x0001FF10
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x00021D38 File Offset: 0x0001FF38
		public unsafe bool IsFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_IsFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_IsFlags)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00021D5C File Offset: 0x0001FF5C
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00021D90 File Offset: 0x0001FF90
		public unsafe Il2CppStructArray<ulong> Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00021DB8 File Offset: 0x0001FFB8
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00021DEC File Offset: 0x0001FFEC
		public unsafe Il2CppStringArray Names
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_Names);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_Names), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00021E14 File Offset: 0x00020014
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x00021E48 File Offset: 0x00020048
		public unsafe Il2CppStringArray ResolvedNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_ResolvedNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumInfo.NativeFieldInfoPtr_ResolvedNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeFieldInfoPtr_IsFlags;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeFieldInfoPtr_Values;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeFieldInfoPtr_Names;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeFieldInfoPtr_ResolvedNames;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Il2CppStructArray_1_UInt64_Il2CppStringArray_Il2CppStringArray_0;
	}
}
