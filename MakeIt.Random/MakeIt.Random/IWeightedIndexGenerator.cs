using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000068 RID: 104
	public class IWeightedIndexGenerator<TWeight, TWeightSum> : Il2CppObjectBase
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0001B764 File Offset: 0x00019964
		public unsafe virtual TWeightSum weightSum
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_get_weightSum_Public_Abstract_Virtual_New_get_TWeightSum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TWeightSum>(intPtr, false, true);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0001B7BC File Offset: 0x000199BC
		[CallerCount(0)]
		public unsafe virtual int Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001B818 File Offset: 0x00019A18
		[CallerCount(0)]
		public unsafe virtual int Next(out TWeight weight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(TWeight).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref weight;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Int32_byref_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(TWeight).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0001B8D8 File Offset: 0x00019AD8
		[CallerCount(0)]
		public unsafe virtual void UpdateWeights()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0001B928 File Offset: 0x00019B28
		[CallerCount(0)]
		public unsafe virtual void UpdateWeights(Il2CppArrayBase<TWeight> weights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001B98C File Offset: 0x00019B8C
		[CallerCount(0)]
		public unsafe virtual void UpdateWeights(int elementCount, Func<int, TWeight> weightsAccessor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001BA04 File Offset: 0x00019C04
		// Note: this type is marked as 'beforefieldinit'.
		static IWeightedIndexGenerator()
		{
			Il2CppClassPointerStore<IWeightedIndexGenerator<TWeight, TWeightSum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "IWeightedIndexGenerator`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeight>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeightSum>.NativeClassPtr))
			})).TypeHandle.value);
			IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_get_weightSum_Public_Abstract_Virtual_New_get_TWeightSum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedIndexGenerator<TWeight, TWeightSum>>.NativeClassPtr, 100663936);
			IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedIndexGenerator<TWeight, TWeightSum>>.NativeClassPtr, 100663937);
			IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Int32_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedIndexGenerator<TWeight, TWeightSum>>.NativeClassPtr, 100663938);
			IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedIndexGenerator<TWeight, TWeightSum>>.NativeClassPtr, 100663939);
			IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedIndexGenerator<TWeight, TWeightSum>>.NativeClassPtr, 100663940);
			IWeightedIndexGenerator<TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedIndexGenerator<TWeight, TWeightSum>>.NativeClassPtr, 100663941);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000021DE File Offset: 0x000003DE
		public IWeightedIndexGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_get_weightSum_Public_Abstract_Virtual_New_get_TWeightSum_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Int32_byref_TWeight_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0;
	}
}
