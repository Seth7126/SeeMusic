using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000525 RID: 1317
	public sealed class OSPlatform : ValueType
	{
		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06004140 RID: 16704 RVA: 0x001629DC File Offset: 0x00160BDC
		public unsafe static OSPlatform Linux
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334121, XrefRangeEnd = 1334125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_get_Linux_Public_Static_get_OSPlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new OSPlatform(intPtr);
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06004141 RID: 16705 RVA: 0x00162A18 File Offset: 0x00160C18
		public unsafe static OSPlatform prop_OSPlatform_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334125, XrefRangeEnd = 1334129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_get_OSX_Public_Static_get_OSPlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new OSPlatform(intPtr);
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06004142 RID: 16706 RVA: 0x00162A54 File Offset: 0x00160C54
		public unsafe static OSPlatform Windows
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334129, XrefRangeEnd = 1334133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_get_Windows_Public_Static_get_OSPlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new OSPlatform(intPtr);
			}
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x00162A90 File Offset: 0x00160C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334133, XrefRangeEnd = 1334149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OSPlatform(string osPlatform)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(osPlatform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr__ctor_Private_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004144 RID: 16708 RVA: 0x00162AF8 File Offset: 0x00160CF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1334150, RefRangeEnd = 1334151, XrefRangeStart = 1334149, XrefRangeEnd = 1334150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static OSPlatform Create(string osPlatform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(osPlatform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_Create_Public_Static_OSPlatform_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new OSPlatform(intPtr);
			}
		}

		// Token: 0x06004145 RID: 16709 RVA: 0x00162B4C File Offset: 0x00160D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334151, XrefRangeEnd = 1334155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(OSPlatform other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_OSPlatform_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004146 RID: 16710 RVA: 0x00162BC0 File Offset: 0x00160DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334155, XrefRangeEnd = 1334156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(string other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_Equals_Internal_Boolean_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004147 RID: 16711 RVA: 0x00162C2C File Offset: 0x00160E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334156, XrefRangeEnd = 1334165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004148 RID: 16712 RVA: 0x00162C98 File Offset: 0x00160E98
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x00162CF0 File Offset: 0x00160EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334165, XrefRangeEnd = 1334167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600414A RID: 16714 RVA: 0x00162D40 File Offset: 0x00160F40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334167, XrefRangeEnd = 1334174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(OSPlatform left, OSPlatform right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OSPlatform.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_OSPlatform_OSPlatform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600414B RID: 16715 RVA: 0x00162DBC File Offset: 0x00160FBC
		// Note: this type is marked as 'beforefieldinit'.
		static OSPlatform()
		{
			Il2CppClassPointerStore<OSPlatform>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "OSPlatform");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr);
			OSPlatform.NativeFieldInfoPtr__osPlatform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, "_osPlatform");
			OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, "<Linux>k__BackingField");
			OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, "<OSX>k__BackingField");
			OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, "<Windows>k__BackingField");
			OSPlatform.NativeMethodInfoPtr_get_Linux_Public_Static_get_OSPlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672007);
			OSPlatform.NativeMethodInfoPtr_get_OSX_Public_Static_get_OSPlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672008);
			OSPlatform.NativeMethodInfoPtr_get_Windows_Public_Static_get_OSPlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672009);
			OSPlatform.NativeMethodInfoPtr__ctor_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672010);
			OSPlatform.NativeMethodInfoPtr_Create_Public_Static_OSPlatform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672011);
			OSPlatform.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_OSPlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672012);
			OSPlatform.NativeMethodInfoPtr_Equals_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672013);
			OSPlatform.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672014);
			OSPlatform.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672015);
			OSPlatform.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672016);
			OSPlatform.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_OSPlatform_OSPlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, 100672017);
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x00007B0B File Offset: 0x00005D0B
		public OSPlatform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600414D RID: 16717 RVA: 0x00162F18 File Offset: 0x00161118
		public OSPlatform()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr))
		{
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x0600414E RID: 16718 RVA: 0x00162F2C File Offset: 0x0016112C
		// (set) Token: 0x0600414F RID: 16719 RVA: 0x00162F55 File Offset: 0x00161155
		public unsafe string _osPlatform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSPlatform.NativeFieldInfoPtr__osPlatform);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OSPlatform.NativeFieldInfoPtr__osPlatform), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06004150 RID: 16720 RVA: 0x00162F7C File Offset: 0x0016117C
		// (set) Token: 0x06004151 RID: 16721 RVA: 0x00162FBF File Offset: 0x001611BF
		public unsafe static OSPlatform field_Private_Static_OSPlatform_0
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_0, intPtr);
				return new OSPlatform(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06004152 RID: 16722 RVA: 0x00162FDC File Offset: 0x001611DC
		// (set) Token: 0x06004153 RID: 16723 RVA: 0x0016301F File Offset: 0x0016121F
		public unsafe static OSPlatform field_Private_Static_OSPlatform_1
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_1, intPtr);
				return new OSPlatform(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_1, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06004154 RID: 16724 RVA: 0x0016303C File Offset: 0x0016123C
		// (set) Token: 0x06004155 RID: 16725 RVA: 0x0016307F File Offset: 0x0016127F
		public unsafe static OSPlatform field_Private_Static_OSPlatform_2
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_2, intPtr);
				return new OSPlatform(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<OSPlatform>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OSPlatform.NativeFieldInfoPtr_field_Private_Static_OSPlatform_2, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x040036A1 RID: 13985
		private static readonly IntPtr NativeFieldInfoPtr__osPlatform;

		// Token: 0x040036A2 RID: 13986
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_OSPlatform_0;

		// Token: 0x040036A3 RID: 13987
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_OSPlatform_1;

		// Token: 0x040036A4 RID: 13988
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_OSPlatform_2;

		// Token: 0x040036A5 RID: 13989
		private static readonly IntPtr NativeMethodInfoPtr_get_Linux_Public_Static_get_OSPlatform_0;

		// Token: 0x040036A6 RID: 13990
		private static readonly IntPtr NativeMethodInfoPtr_get_OSX_Public_Static_get_OSPlatform_0;

		// Token: 0x040036A7 RID: 13991
		private static readonly IntPtr NativeMethodInfoPtr_get_Windows_Public_Static_get_OSPlatform_0;

		// Token: 0x040036A8 RID: 13992
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_0;

		// Token: 0x040036A9 RID: 13993
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_OSPlatform_String_0;

		// Token: 0x040036AA RID: 13994
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_OSPlatform_0;

		// Token: 0x040036AB RID: 13995
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Internal_Boolean_String_0;

		// Token: 0x040036AC RID: 13996
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040036AD RID: 13997
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040036AE RID: 13998
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040036AF RID: 13999
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_OSPlatform_OSPlatform_0;
	}
}
