using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000069 RID: 105
	public class IWeightedElementGenerator<TElement, TWeight, TWeightSum> : Il2CppObjectBase
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0001BAF0 File Offset: 0x00019CF0
		public unsafe virtual TWeightSum weightSum
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_get_weightSum_Public_Abstract_Virtual_New_get_TWeightSum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TWeightSum>(intPtr, false, true);
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0001BB48 File Offset: 0x00019D48
		[CallerCount(0)]
		public unsafe virtual TElement Next(out TWeight weight)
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
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(TWeight).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
				}
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr3, false, true);
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001BC04 File Offset: 0x00019E04
		[CallerCount(0)]
		public unsafe virtual int NextIndex(out TWeight weight)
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
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_byref_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(TWeight).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0001BCC4 File Offset: 0x00019EC4
		[CallerCount(0)]
		public unsafe virtual TElement Next(out int index, out TWeight weight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_Int32_byref_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(TWeight).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				weight = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TWeight>(intPtr5, false, false));
			}
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr3, false, true);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001BD94 File Offset: 0x00019F94
		[CallerCount(0)]
		public unsafe virtual void UpdateWeights()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001BDE4 File Offset: 0x00019FE4
		[CallerCount(0)]
		public unsafe virtual void UpdateWeights(Il2CppArrayBase<TWeight> weights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001BE48 File Offset: 0x0001A048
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001BEC0 File Offset: 0x0001A0C0
		// Note: this type is marked as 'beforefieldinit'.
		static IWeightedElementGenerator()
		{
			Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "IWeightedElementGenerator`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeight>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeightSum>.NativeClassPtr))
			})).TypeHandle.value);
			IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_get_weightSum_Public_Abstract_Virtual_New_get_TWeightSum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr, 100663942);
			IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr, 100663943);
			IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr, 100663944);
			IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_Int32_byref_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr, 100663945);
			IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr, 100663946);
			IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr, 100663947);
			IWeightedElementGenerator<TElement, TWeight, TWeightSum>.NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IWeightedElementGenerator<TElement, TWeight, TWeightSum>>.NativeClassPtr, 100663948);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000021DE File Offset: 0x000003DE
		public IWeightedElementGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_get_weightSum_Public_Abstract_Virtual_New_get_TWeightSum_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_TWeight_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_byref_TWeight_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_Int32_byref_TWeight_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_TWeight_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWeights_Public_Abstract_Virtual_New_Void_Int32_Func_2_Int32_TWeight_0;
	}
}
