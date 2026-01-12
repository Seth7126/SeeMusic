using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000009 RID: 9
	public sealed class CSharpArgumentInfo : Object
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00003494 File Offset: 0x00001694
		public unsafe CSharpArgumentInfoFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_Flags_Private_get_CSharpArgumentInfoFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000034E4 File Offset: 0x000016E4
		public unsafe string Name
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_Name_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003530 File Offset: 0x00001730
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 556177, RefRangeEnd = 556179, XrefRangeStart = 556177, XrefRangeEnd = 556179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CSharpArgumentInfo(CSharpArgumentInfoFlags flags, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr__ctor_Private_Void_CSharpArgumentInfoFlags_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000035A8 File Offset: 0x000017A8
		[CallerCount(380)]
		[CachedScanResults(RefRangeStart = 959983, RefRangeEnd = 960363, XrefRangeStart = 959978, XrefRangeEnd = 959983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CSharpArgumentInfo Create(CSharpArgumentInfoFlags flags, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_Create_Public_Static_CSharpArgumentInfo_CSharpArgumentInfoFlags_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr3) : null;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000361C File Offset: 0x0000181C
		public unsafe bool UseCompileTimeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_UseCompileTimeType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000366C File Offset: 0x0000186C
		public unsafe bool LiteralConstant
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 930685, RefRangeEnd = 930686, XrefRangeStart = 930685, XrefRangeEnd = 930686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_LiteralConstant_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000036BC File Offset: 0x000018BC
		public unsafe bool NamedArgument
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_NamedArgument_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000370C File Offset: 0x0000190C
		public unsafe bool IsByRefOrOut
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_IsByRefOrOut_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000375C File Offset: 0x0000195C
		public unsafe bool IsOut
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_IsOut_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000037AC File Offset: 0x000019AC
		public unsafe bool IsStaticType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpArgumentInfo.NativeMethodInfoPtr_get_IsStaticType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000037FC File Offset: 0x000019FC
		// Note: this type is marked as 'beforefieldinit'.
		static CSharpArgumentInfo()
		{
			Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpArgumentInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr);
			CSharpArgumentInfo.NativeFieldInfoPtr_None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, "None");
			CSharpArgumentInfo.NativeFieldInfoPtr_field_Private_CSharpArgumentInfoFlags_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, "<Flags>k__BackingField");
			CSharpArgumentInfo.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, "<Name>k__BackingField");
			CSharpArgumentInfo.NativeMethodInfoPtr_get_Flags_Private_get_CSharpArgumentInfoFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663324);
			CSharpArgumentInfo.NativeMethodInfoPtr_get_Name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663325);
			CSharpArgumentInfo.NativeMethodInfoPtr__ctor_Private_Void_CSharpArgumentInfoFlags_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663326);
			CSharpArgumentInfo.NativeMethodInfoPtr_Create_Public_Static_CSharpArgumentInfo_CSharpArgumentInfoFlags_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663327);
			CSharpArgumentInfo.NativeMethodInfoPtr_get_UseCompileTimeType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663328);
			CSharpArgumentInfo.NativeMethodInfoPtr_get_LiteralConstant_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663329);
			CSharpArgumentInfo.NativeMethodInfoPtr_get_NamedArgument_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663330);
			CSharpArgumentInfo.NativeMethodInfoPtr_get_IsByRefOrOut_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663331);
			CSharpArgumentInfo.NativeMethodInfoPtr_get_IsOut_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663332);
			CSharpArgumentInfo.NativeMethodInfoPtr_get_IsStaticType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpArgumentInfo>.NativeClassPtr, 100663333);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000020F4 File Offset: 0x000002F4
		public CSharpArgumentInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003930 File Offset: 0x00001B30
		// (set) Token: 0x0600003F RID: 63 RVA: 0x0000395B File Offset: 0x00001B5B
		public unsafe static CSharpArgumentInfo None
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CSharpArgumentInfo.NativeFieldInfoPtr_None, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CSharpArgumentInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CSharpArgumentInfo.NativeFieldInfoPtr_None, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003970 File Offset: 0x00001B70
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003998 File Offset: 0x00001B98
		public unsafe CSharpArgumentInfoFlags field_Private_CSharpArgumentInfoFlags_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpArgumentInfo.NativeFieldInfoPtr_field_Private_CSharpArgumentInfoFlags_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpArgumentInfo.NativeFieldInfoPtr_field_Private_CSharpArgumentInfoFlags_0)) = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000039BC File Offset: 0x00001BBC
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000039E5 File Offset: 0x00001BE5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpArgumentInfo.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpArgumentInfo.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeFieldInfoPtr_None;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CSharpArgumentInfoFlags_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Private_get_CSharpArgumentInfoFlags_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_String_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_CSharpArgumentInfoFlags_String_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_CSharpArgumentInfo_CSharpArgumentInfoFlags_String_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_get_UseCompileTimeType_Internal_get_Boolean_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_get_LiteralConstant_Internal_get_Boolean_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_get_NamedArgument_Internal_get_Boolean_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_get_IsByRefOrOut_Internal_get_Boolean_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOut_Internal_get_Boolean_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStaticType_Internal_get_Boolean_0;
	}
}
