using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x0200000F RID: 15
	public class ContextualMethodInfo : ContextualMemberInfo
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00003D14 File Offset: 0x00001F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143487, XrefRangeEnd = 1143494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextualMethodInfo(MethodInfo methodInfo, ContextualParameterInfo returnParameter, IEnumerable<ContextualParameterInfo> parameters)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(methodInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnParameter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMethodInfo.NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_ContextualParameterInfo_IEnumerable_1_ContextualParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003DA8 File Offset: 0x00001FA8
		public unsafe MethodInfo MethodInfo
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMethodInfo.NativeMethodInfoPtr_get_MethodInfo_Public_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003E00 File Offset: 0x00002000
		public unsafe override string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualMethodInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003E58 File Offset: 0x00002058
		public unsafe ContextualParameterInfo ReturnParameter
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMethodInfo.NativeMethodInfoPtr_get_ReturnParameter_Public_get_ContextualParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualParameterInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003EB0 File Offset: 0x000020B0
		public unsafe override MemberInfo MemberInfo
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualMethodInfo.NativeMethodInfoPtr_get_MemberInfo_Public_Virtual_get_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003F14 File Offset: 0x00002114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143494, XrefRangeEnd = 1143537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualMethodInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003F6C File Offset: 0x0000216C
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualMethodInfo()
		{
			Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ContextualMethodInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr);
			ContextualMethodInfo.NativeFieldInfoPtr_field_Private_MethodInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, "<MethodInfo>k__BackingField");
			ContextualMethodInfo.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_ContextualParameterInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, "<Parameters>k__BackingField");
			ContextualMethodInfo.NativeFieldInfoPtr_field_Private_ContextualParameterInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, "<ReturnParameter>k__BackingField");
			ContextualMethodInfo.NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_ContextualParameterInfo_IEnumerable_1_ContextualParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, 100663341);
			ContextualMethodInfo.NativeMethodInfoPtr_get_MethodInfo_Public_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, 100663342);
			ContextualMethodInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, 100663343);
			ContextualMethodInfo.NativeMethodInfoPtr_get_ReturnParameter_Public_get_ContextualParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, 100663344);
			ContextualMethodInfo.NativeMethodInfoPtr_get_MemberInfo_Public_Virtual_get_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, 100663345);
			ContextualMethodInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMethodInfo>.NativeClassPtr, 100663346);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000349C File Offset: 0x0000169C
		public ContextualMethodInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00004050 File Offset: 0x00002250
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00004084 File Offset: 0x00002284
		public unsafe MethodInfo field_Private_MethodInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMethodInfo.NativeFieldInfoPtr_field_Private_MethodInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMethodInfo.NativeFieldInfoPtr_field_Private_MethodInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000040AC File Offset: 0x000022AC
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000040E0 File Offset: 0x000022E0
		public unsafe Il2CppReferenceArray<ContextualParameterInfo> field_Private_Il2CppReferenceArray_1_ContextualParameterInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMethodInfo.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_ContextualParameterInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualParameterInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMethodInfo.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_ContextualParameterInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00004108 File Offset: 0x00002308
		// (set) Token: 0x0600006F RID: 111 RVA: 0x0000413C File Offset: 0x0000233C
		public unsafe ContextualParameterInfo field_Private_ContextualParameterInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMethodInfo.NativeFieldInfoPtr_field_Private_ContextualParameterInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualParameterInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMethodInfo.NativeFieldInfoPtr_field_Private_ContextualParameterInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodInfo_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_ContextualParameterInfo_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextualParameterInfo_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_ContextualParameterInfo_IEnumerable_1_ContextualParameterInfo_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_get_MethodInfo_Public_get_MethodInfo_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnParameter_Public_get_ContextualParameterInfo_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberInfo_Public_Virtual_get_MemberInfo_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
