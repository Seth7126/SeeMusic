using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E6 RID: 742
	public class UxmlFactory<TCreatedType> : UxmlFactory<TCreatedType, VisualElement.UxmlTraits> where TCreatedType : VisualElement, new()
	{
		// Token: 0x060026B8 RID: 9912 RVA: 0x000B6B20 File Offset: 0x000B4D20
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 615500, RefRangeEnd = 615507, XrefRangeStart = 615500, XrefRangeEnd = 615507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlFactory<TCreatedType>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlFactory<TCreatedType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x000B6B6C File Offset: 0x000B4D6C
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlFactory()
		{
			Il2CppClassPointerStore<UxmlFactory<TCreatedType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlFactory`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCreatedType>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlFactory<TCreatedType>>.NativeClassPtr);
			UxmlFactory<TCreatedType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFactory<TCreatedType>>.NativeClassPtr, 100667831);
		}

		// Token: 0x060026BA RID: 9914 RVA: 0x000B6BEB File Offset: 0x000B4DEB
		public UxmlFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B12 RID: 6930
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
