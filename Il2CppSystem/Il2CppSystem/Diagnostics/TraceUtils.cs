using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000116 RID: 278
	public static class TraceUtils : Object
	{
		// Token: 0x06000F75 RID: 3957 RVA: 0x000506E8 File Offset: 0x0004E8E8
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetRuntimeObject(string className, Type baseType, string initializeData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(initializeData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceUtils.NativeMethodInfoPtr_GetRuntimeObject_Internal_Static_Object_String_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00050778 File Offset: 0x0004E978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581679, XrefRangeEnd = 581692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ConvertToBaseTypeOrEnum(string value, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceUtils.NativeMethodInfoPtr_ConvertToBaseTypeOrEnum_Private_Static_Object_String_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x000507F0 File Offset: 0x0004E9F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void VerifyAttributes(IDictionary attributes, Il2CppStringArray supportedAttributes, Object parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(supportedAttributes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TraceUtils.NativeMethodInfoPtr_VerifyAttributes_Internal_Static_Void_IDictionary_Il2CppStringArray_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x0005086C File Offset: 0x0004EA6C
		// Note: this type is marked as 'beforefieldinit'.
		static TraceUtils()
		{
			Il2CppClassPointerStore<TraceUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "TraceUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TraceUtils>.NativeClassPtr);
			TraceUtils.NativeMethodInfoPtr_GetRuntimeObject_Internal_Static_Object_String_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceUtils>.NativeClassPtr, 100665251);
			TraceUtils.NativeMethodInfoPtr_ConvertToBaseTypeOrEnum_Private_Static_Object_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceUtils>.NativeClassPtr, 100665252);
			TraceUtils.NativeMethodInfoPtr_VerifyAttributes_Internal_Static_Void_IDictionary_Il2CppStringArray_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TraceUtils>.NativeClassPtr, 100665253);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0000257C File Offset: 0x0000077C
		public TraceUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C2B RID: 3115
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeObject_Internal_Static_Object_String_Type_String_0;

		// Token: 0x04000C2C RID: 3116
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToBaseTypeOrEnum_Private_Static_Object_String_Type_0;

		// Token: 0x04000C2D RID: 3117
		private static readonly IntPtr NativeMethodInfoPtr_VerifyAttributes_Internal_Static_Void_IDictionary_Il2CppStringArray_Object_0;
	}
}
