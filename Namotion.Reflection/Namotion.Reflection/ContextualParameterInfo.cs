using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x02000010 RID: 16
	public class ContextualParameterInfo : ContextualType
	{
		// Token: 0x06000070 RID: 112 RVA: 0x00004164 File Offset: 0x00002364
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1143567, RefRangeEnd = 1143569, XrefRangeStart = 1143537, XrefRangeEnd = 1143567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextualParameterInfo(ParameterInfo parameterInfo, ref int nullableFlagsIndex, Il2CppStructArray<byte> nullableFlags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameterInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nullableFlagsIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullableFlags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_ParameterInfo_byref_Int32_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000041F4 File Offset: 0x000023F4
		public unsafe ParameterInfo ParameterInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualParameterInfo.NativeMethodInfoPtr_get_ParameterInfo_Public_get_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000424C File Offset: 0x0000244C
		public unsafe string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143569, XrefRangeEnd = 1143570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualParameterInfo.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004298 File Offset: 0x00002498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143570, XrefRangeEnd = 1143576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualParameterInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000042F0 File Offset: 0x000024F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1143591, RefRangeEnd = 1143592, XrefRangeStart = 1143576, XrefRangeEnd = 1143591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Attribute> GetContextualAttributes(ParameterInfo parameterInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameterInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualParameterInfo.NativeMethodInfoPtr_GetContextualAttributes_Private_Static_Il2CppReferenceArray_1_Attribute_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004350 File Offset: 0x00002550
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualParameterInfo()
		{
			Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ContextualParameterInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr);
			ContextualParameterInfo.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr, "_name");
			ContextualParameterInfo.NativeFieldInfoPtr_field_Private_ParameterInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr, "<ParameterInfo>k__BackingField");
			ContextualParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_ParameterInfo_byref_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr, 100663347);
			ContextualParameterInfo.NativeMethodInfoPtr_get_ParameterInfo_Public_get_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr, 100663348);
			ContextualParameterInfo.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr, 100663349);
			ContextualParameterInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr, 100663350);
			ContextualParameterInfo.NativeMethodInfoPtr_GetContextualAttributes_Private_Static_Il2CppReferenceArray_1_Attribute_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualParameterInfo>.NativeClassPtr, 100663351);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000440C File Offset: 0x0000260C
		public ContextualParameterInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00004418 File Offset: 0x00002618
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00004441 File Offset: 0x00002641
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualParameterInfo.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualParameterInfo.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004468 File Offset: 0x00002668
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000449C File Offset: 0x0000269C
		public unsafe ParameterInfo field_Private_ParameterInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualParameterInfo.NativeFieldInfoPtr_field_Private_ParameterInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParameterInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualParameterInfo.NativeFieldInfoPtr_field_Private_ParameterInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ParameterInfo_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParameterInfo_byref_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterInfo_Public_get_ParameterInfo_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_GetContextualAttributes_Private_Static_Il2CppReferenceArray_1_Attribute_ParameterInfo_0;
	}
}
