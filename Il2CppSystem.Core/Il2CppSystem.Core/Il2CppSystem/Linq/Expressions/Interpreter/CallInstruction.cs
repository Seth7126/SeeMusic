using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000158 RID: 344
	public class CallInstruction : Instruction
	{
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0004E914 File Offset: 0x0004CB14
		public unsafe virtual int ArgumentCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallInstruction.NativeMethodInfoPtr_get_ArgumentCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0004E970 File Offset: 0x0004CB70
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861199, XrefRangeEnd = 861201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0004E9C8 File Offset: 0x0004CBC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861206, RefRangeEnd = 861207, XrefRangeStart = 861201, XrefRangeEnd = 861206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallInstruction Create(MethodInfo info)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_Create_Public_Static_CallInstruction_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallInstruction>(intPtr3) : null;
			}
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0004EA28 File Offset: 0x0004CC28
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 861225, RefRangeEnd = 861232, XrefRangeStart = 861207, XrefRangeEnd = 861225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallInstruction Create(MethodInfo info, Il2CppReferenceArray<ParameterInfo> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_Create_Public_Static_CallInstruction_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallInstruction>(intPtr3) : null;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0004EAA0 File Offset: 0x0004CCA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861302, RefRangeEnd = 861303, XrefRangeStart = 861232, XrefRangeEnd = 861302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallInstruction GetArrayAccessor(MethodInfo info, int argumentCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_GetArrayAccessor_Private_Static_CallInstruction_MethodInfo_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallInstruction>(intPtr3) : null;
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0004EB14 File Offset: 0x0004CD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861303, XrefRangeEnd = 861305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ArrayItemSetter1(Array array, int index0, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_ArrayItemSetter1_Public_Static_Void_Array_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0004EB8C File Offset: 0x0004CD8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861305, XrefRangeEnd = 861307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ArrayItemSetter2(Array array, int index0, int index1, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_ArrayItemSetter2_Public_Static_Void_Array_Int32_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0004EC14 File Offset: 0x0004CE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861307, XrefRangeEnd = 861308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ArrayItemSetter3(Array array, int index0, int index1, int index2, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_ArrayItemSetter3_Public_Static_Void_Array_Int32_Int32_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x0004ECB0 File Offset: 0x0004CEB0
		public unsafe override int ConsumedStack
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 851172, RefRangeEnd = 851177, XrefRangeStart = 851172, XrefRangeEnd = 851177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0004ED0C File Offset: 0x0004CF0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 861320, RefRangeEnd = 861322, XrefRangeStart = 861308, XrefRangeEnd = 861320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetLightLambdaTarget(Object instance, out LightLambda lightLambda)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_TryGetLightLambdaTarget_Protected_Static_Boolean_Object_byref_LightLambda_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			lightLambda = ((intPtr4 == 0) ? null : new LightLambda(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0004ED94 File Offset: 0x0004CF94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861322, XrefRangeEnd = 861325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object InterpretLambdaInvoke(LightLambda targetLambda, Il2CppReferenceArray<Object> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetLambda);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr_InterpretLambdaInvoke_Protected_Object_LightLambda_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0004EE1C File Offset: 0x0004D01C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInstruction.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0004EE68 File Offset: 0x0004D068
		// Note: this type is marked as 'beforefieldinit'.
		static CallInstruction()
		{
			Il2CppClassPointerStore<CallInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "CallInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr);
			CallInstruction.NativeMethodInfoPtr_get_ArgumentCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664992);
			CallInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664993);
			CallInstruction.NativeMethodInfoPtr_Create_Public_Static_CallInstruction_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664994);
			CallInstruction.NativeMethodInfoPtr_Create_Public_Static_CallInstruction_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664995);
			CallInstruction.NativeMethodInfoPtr_GetArrayAccessor_Private_Static_CallInstruction_MethodInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664996);
			CallInstruction.NativeMethodInfoPtr_ArrayItemSetter1_Public_Static_Void_Array_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664997);
			CallInstruction.NativeMethodInfoPtr_ArrayItemSetter2_Public_Static_Void_Array_Int32_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664998);
			CallInstruction.NativeMethodInfoPtr_ArrayItemSetter3_Public_Static_Void_Array_Int32_Int32_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100664999);
			CallInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100665000);
			CallInstruction.NativeMethodInfoPtr_TryGetLightLambdaTarget_Protected_Static_Boolean_Object_byref_LightLambda_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100665001);
			CallInstruction.NativeMethodInfoPtr_InterpretLambdaInvoke_Protected_Object_LightLambda_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100665002);
			CallInstruction.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInstruction>.NativeClassPtr, 100665003);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0004AD90 File Offset: 0x00048F90
		public CallInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_CallInstruction_MethodInfo_0;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_CallInstruction_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeMethodInfoPtr_GetArrayAccessor_Private_Static_CallInstruction_MethodInfo_Int32_0;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeMethodInfoPtr_ArrayItemSetter1_Public_Static_Void_Array_Int32_Object_0;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_ArrayItemSetter2_Public_Static_Void_Array_Int32_Int32_Object_0;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeMethodInfoPtr_ArrayItemSetter3_Public_Static_Void_Array_Int32_Int32_Int32_Object_0;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeMethodInfoPtr_TryGetLightLambdaTarget_Protected_Static_Boolean_Object_byref_LightLambda_0;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeMethodInfoPtr_InterpretLambdaInvoke_Protected_Object_LightLambda_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
