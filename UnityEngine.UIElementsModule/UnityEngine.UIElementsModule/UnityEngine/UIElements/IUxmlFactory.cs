using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E4 RID: 740
	public class IUxmlFactory : Il2CppObjectBase
	{
		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x000B63F0 File Offset: 0x000B45F0
		public unsafe virtual string uxmlQualifiedName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUxmlFactory.NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000B6448 File Offset: 0x000B4648
		[CallerCount(0)]
		public unsafe virtual bool AcceptsAttributeBag(IUxmlAttributes bag, CreationContext cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUxmlFactory.NativeMethodInfoPtr_AcceptsAttributeBag_Public_Abstract_Virtual_New_Boolean_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000B64D8 File Offset: 0x000B46D8
		[CallerCount(0)]
		public unsafe virtual VisualElement Create(IUxmlAttributes bag, CreationContext cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUxmlFactory.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000B6570 File Offset: 0x000B4770
		// Note: this type is marked as 'beforefieldinit'.
		static IUxmlFactory()
		{
			Il2CppClassPointerStore<IUxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IUxmlFactory");
			IUxmlFactory.NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUxmlFactory>.NativeClassPtr, 100667822);
			IUxmlFactory.NativeMethodInfoPtr_AcceptsAttributeBag_Public_Abstract_Virtual_New_Boolean_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUxmlFactory>.NativeClassPtr, 100667823);
			IUxmlFactory.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUxmlFactory>.NativeClassPtr, 100667824);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IUxmlFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B08 RID: 6920
		private static readonly IntPtr NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04001B09 RID: 6921
		private static readonly IntPtr NativeMethodInfoPtr_AcceptsAttributeBag_Public_Abstract_Virtual_New_Boolean_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001B0A RID: 6922
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_VisualElement_IUxmlAttributes_CreationContext_0;
	}
}
