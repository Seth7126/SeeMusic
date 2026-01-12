using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace NatML
{
	// Token: 0x02000006 RID: 6
	public class IMLPredictor<TOutput> : Il2CppObjectBase
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000023F4 File Offset: 0x000005F4
		[CallerCount(0)]
		public unsafe virtual TOutput Predict(Il2CppReferenceArray<MLFeature> inputs = null)
		{
			if (inputs == null)
			{
				inputs = new Il2CppReferenceArray<MLFeature>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMLPredictor<TOutput>.NativeMethodInfoPtr_Predict_Public_Abstract_Virtual_New_TOutput_Il2CppReferenceArray_1_MLFeature_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TOutput>(intPtr, false, true);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002478 File Offset: 0x00000678
		public virtual TOutput Predict(params MLFeature[] inputs)
		{
			return this.Predict(new Il2CppReferenceArray<MLFeature>(inputs));
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000248C File Offset: 0x0000068C
		// Note: this type is marked as 'beforefieldinit'.
		static IMLPredictor()
		{
			Il2CppClassPointerStore<IMLPredictor<TOutput>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "IMLPredictor`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOutput>.NativeClassPtr)) })).TypeHandle.value);
			IMLPredictor<TOutput>.NativeMethodInfoPtr_Predict_Public_Abstract_Virtual_New_TOutput_Il2CppReferenceArray_1_MLFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMLPredictor<TOutput>>.NativeClassPtr, 100663302);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002501 File Offset: 0x00000701
		public IMLPredictor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_Predict_Public_Abstract_Virtual_New_TOutput_Il2CppReferenceArray_1_MLFeature_0;
	}
}
