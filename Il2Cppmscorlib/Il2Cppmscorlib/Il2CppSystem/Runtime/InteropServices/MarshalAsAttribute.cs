using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200054E RID: 1358
	public sealed class MarshalAsAttribute : Attribute
	{
		// Token: 0x06004278 RID: 17016 RVA: 0x001688B4 File Offset: 0x00166AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336021, XrefRangeEnd = 1336022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarshalAsAttribute(UnmanagedType unmanagedType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unmanagedType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalAsAttribute.NativeMethodInfoPtr__ctor_Public_Void_UnmanagedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06004279 RID: 17017 RVA: 0x00168914 File Offset: 0x00166B14
		public unsafe UnmanagedType Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalAsAttribute.NativeMethodInfoPtr_get_Value_Public_get_UnmanagedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600427A RID: 17018 RVA: 0x00168964 File Offset: 0x00166B64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1336025, RefRangeEnd = 1336026, XrefRangeStart = 1336022, XrefRangeEnd = 1336025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarshalAsAttribute Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalAsAttribute.NativeMethodInfoPtr_Copy_Internal_MarshalAsAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MarshalAsAttribute>(intPtr3) : null;
		}

		// Token: 0x0600427B RID: 17019 RVA: 0x001689BC File Offset: 0x00166BBC
		// Note: this type is marked as 'beforefieldinit'.
		static MarshalAsAttribute()
		{
			Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "MarshalAsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr);
			MarshalAsAttribute.NativeFieldInfoPtr_MarshalCookie = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "MarshalCookie");
			MarshalAsAttribute.NativeFieldInfoPtr_MarshalType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "MarshalType");
			MarshalAsAttribute.NativeFieldInfoPtr_MarshalTypeRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "MarshalTypeRef");
			MarshalAsAttribute.NativeFieldInfoPtr_SafeArrayUserDefinedSubType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "SafeArrayUserDefinedSubType");
			MarshalAsAttribute.NativeFieldInfoPtr_utype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "utype");
			MarshalAsAttribute.NativeFieldInfoPtr_ArraySubType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "ArraySubType");
			MarshalAsAttribute.NativeFieldInfoPtr_SafeArraySubType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "SafeArraySubType");
			MarshalAsAttribute.NativeFieldInfoPtr_SizeConst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "SizeConst");
			MarshalAsAttribute.NativeFieldInfoPtr_IidParameterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "IidParameterIndex");
			MarshalAsAttribute.NativeFieldInfoPtr_SizeParamIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, "SizeParamIndex");
			MarshalAsAttribute.NativeMethodInfoPtr__ctor_Public_Void_UnmanagedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, 100672171);
			MarshalAsAttribute.NativeMethodInfoPtr_get_Value_Public_get_UnmanagedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, 100672172);
			MarshalAsAttribute.NativeMethodInfoPtr_Copy_Internal_MarshalAsAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalAsAttribute>.NativeClassPtr, 100672173);
		}

		// Token: 0x0600427C RID: 17020 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public MarshalAsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x0600427D RID: 17021 RVA: 0x00168AF0 File Offset: 0x00166CF0
		// (set) Token: 0x0600427E RID: 17022 RVA: 0x00168B19 File Offset: 0x00166D19
		public unsafe string MarshalCookie
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_MarshalCookie);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_MarshalCookie), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x0600427F RID: 17023 RVA: 0x00168B40 File Offset: 0x00166D40
		// (set) Token: 0x06004280 RID: 17024 RVA: 0x00168B69 File Offset: 0x00166D69
		public unsafe string MarshalType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_MarshalType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_MarshalType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06004281 RID: 17025 RVA: 0x00168B90 File Offset: 0x00166D90
		// (set) Token: 0x06004282 RID: 17026 RVA: 0x00168BC4 File Offset: 0x00166DC4
		public unsafe Type MarshalTypeRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_MarshalTypeRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_MarshalTypeRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06004283 RID: 17027 RVA: 0x00168BEC File Offset: 0x00166DEC
		// (set) Token: 0x06004284 RID: 17028 RVA: 0x00168C20 File Offset: 0x00166E20
		public unsafe Type SafeArrayUserDefinedSubType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SafeArrayUserDefinedSubType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SafeArrayUserDefinedSubType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06004285 RID: 17029 RVA: 0x00168C48 File Offset: 0x00166E48
		// (set) Token: 0x06004286 RID: 17030 RVA: 0x00168C70 File Offset: 0x00166E70
		public unsafe UnmanagedType utype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_utype);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_utype)) = value;
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06004287 RID: 17031 RVA: 0x00168C94 File Offset: 0x00166E94
		// (set) Token: 0x06004288 RID: 17032 RVA: 0x00168CBC File Offset: 0x00166EBC
		public unsafe UnmanagedType ArraySubType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_ArraySubType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_ArraySubType)) = value;
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06004289 RID: 17033 RVA: 0x00168CE0 File Offset: 0x00166EE0
		// (set) Token: 0x0600428A RID: 17034 RVA: 0x00168D08 File Offset: 0x00166F08
		public unsafe VarEnum SafeArraySubType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SafeArraySubType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SafeArraySubType)) = value;
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x0600428B RID: 17035 RVA: 0x00168D2C File Offset: 0x00166F2C
		// (set) Token: 0x0600428C RID: 17036 RVA: 0x00168D54 File Offset: 0x00166F54
		public unsafe int SizeConst
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SizeConst);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SizeConst)) = value;
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x0600428D RID: 17037 RVA: 0x00168D78 File Offset: 0x00166F78
		// (set) Token: 0x0600428E RID: 17038 RVA: 0x00168DA0 File Offset: 0x00166FA0
		public unsafe int IidParameterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_IidParameterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_IidParameterIndex)) = value;
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x0600428F RID: 17039 RVA: 0x00168DC4 File Offset: 0x00166FC4
		// (set) Token: 0x06004290 RID: 17040 RVA: 0x00168DEC File Offset: 0x00166FEC
		public unsafe short SizeParamIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SizeParamIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalAsAttribute.NativeFieldInfoPtr_SizeParamIndex)) = value;
			}
		}

		// Token: 0x040037E3 RID: 14307
		private static readonly IntPtr NativeFieldInfoPtr_MarshalCookie;

		// Token: 0x040037E4 RID: 14308
		private static readonly IntPtr NativeFieldInfoPtr_MarshalType;

		// Token: 0x040037E5 RID: 14309
		private static readonly IntPtr NativeFieldInfoPtr_MarshalTypeRef;

		// Token: 0x040037E6 RID: 14310
		private static readonly IntPtr NativeFieldInfoPtr_SafeArrayUserDefinedSubType;

		// Token: 0x040037E7 RID: 14311
		private static readonly IntPtr NativeFieldInfoPtr_utype;

		// Token: 0x040037E8 RID: 14312
		private static readonly IntPtr NativeFieldInfoPtr_ArraySubType;

		// Token: 0x040037E9 RID: 14313
		private static readonly IntPtr NativeFieldInfoPtr_SafeArraySubType;

		// Token: 0x040037EA RID: 14314
		private static readonly IntPtr NativeFieldInfoPtr_SizeConst;

		// Token: 0x040037EB RID: 14315
		private static readonly IntPtr NativeFieldInfoPtr_IidParameterIndex;

		// Token: 0x040037EC RID: 14316
		private static readonly IntPtr NativeFieldInfoPtr_SizeParamIndex;

		// Token: 0x040037ED RID: 14317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UnmanagedType_0;

		// Token: 0x040037EE RID: 14318
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_UnmanagedType_0;

		// Token: 0x040037EF RID: 14319
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_MarshalAsAttribute_0;
	}
}
