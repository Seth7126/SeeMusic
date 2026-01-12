using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting.Activation
{
	// Token: 0x02000471 RID: 1137
	public class IConstructionCallMessage : Il2CppObjectBase
	{
		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06003704 RID: 14084 RVA: 0x00132490 File Offset: 0x00130690
		public unsafe virtual Type ActivationType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConstructionCallMessage.NativeMethodInfoPtr_get_ActivationType_Public_Abstract_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06003705 RID: 14085 RVA: 0x001324F4 File Offset: 0x001306F4
		public unsafe virtual string ActivationTypeName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConstructionCallMessage.NativeMethodInfoPtr_get_ActivationTypeName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06003706 RID: 14086 RVA: 0x0013254C File Offset: 0x0013074C
		// (set) Token: 0x06003707 RID: 14087 RVA: 0x001325B0 File Offset: 0x001307B0
		public unsafe virtual IActivator Activator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConstructionCallMessage.NativeMethodInfoPtr_get_Activator_Public_Abstract_Virtual_New_get_IActivator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConstructionCallMessage.NativeMethodInfoPtr_set_Activator_Public_Abstract_Virtual_New_set_Void_IActivator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06003708 RID: 14088 RVA: 0x00132614 File Offset: 0x00130814
		public unsafe virtual Il2CppReferenceArray<Object> CallSiteActivationAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConstructionCallMessage.NativeMethodInfoPtr_get_CallSiteActivationAttributes_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06003709 RID: 14089 RVA: 0x00132678 File Offset: 0x00130878
		public unsafe virtual IList ContextProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConstructionCallMessage.NativeMethodInfoPtr_get_ContextProperties_Public_Abstract_Virtual_New_get_IList_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList>(intPtr3) : null;
			}
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x001326DC File Offset: 0x001308DC
		// Note: this type is marked as 'beforefieldinit'.
		static IConstructionCallMessage()
		{
			Il2CppClassPointerStore<IConstructionCallMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Activation", "IConstructionCallMessage");
			IConstructionCallMessage.NativeMethodInfoPtr_get_ActivationType_Public_Abstract_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConstructionCallMessage>.NativeClassPtr, 100670990);
			IConstructionCallMessage.NativeMethodInfoPtr_get_ActivationTypeName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConstructionCallMessage>.NativeClassPtr, 100670991);
			IConstructionCallMessage.NativeMethodInfoPtr_get_Activator_Public_Abstract_Virtual_New_get_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConstructionCallMessage>.NativeClassPtr, 100670992);
			IConstructionCallMessage.NativeMethodInfoPtr_set_Activator_Public_Abstract_Virtual_New_set_Void_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConstructionCallMessage>.NativeClassPtr, 100670993);
			IConstructionCallMessage.NativeMethodInfoPtr_get_CallSiteActivationAttributes_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConstructionCallMessage>.NativeClassPtr, 100670994);
			IConstructionCallMessage.NativeMethodInfoPtr_get_ContextProperties_Public_Abstract_Virtual_New_get_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConstructionCallMessage>.NativeClassPtr, 100670995);
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x000068BA File Offset: 0x00004ABA
		public IConstructionCallMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F86 RID: 12166
		private static readonly IntPtr NativeMethodInfoPtr_get_ActivationType_Public_Abstract_Virtual_New_get_Type_0;

		// Token: 0x04002F87 RID: 12167
		private static readonly IntPtr NativeMethodInfoPtr_get_ActivationTypeName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04002F88 RID: 12168
		private static readonly IntPtr NativeMethodInfoPtr_get_Activator_Public_Abstract_Virtual_New_get_IActivator_0;

		// Token: 0x04002F89 RID: 12169
		private static readonly IntPtr NativeMethodInfoPtr_set_Activator_Public_Abstract_Virtual_New_set_Void_IActivator_0;

		// Token: 0x04002F8A RID: 12170
		private static readonly IntPtr NativeMethodInfoPtr_get_CallSiteActivationAttributes_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002F8B RID: 12171
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextProperties_Public_Abstract_Virtual_New_get_IList_0;
	}
}
