using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x02000134 RID: 308
	public class IObjectSubclassingController : Il2CppObjectBase
	{
		// Token: 0x06000B5F RID: 2911 RVA: 0x0003B8AC File Offset: 0x00039AAC
		[CallerCount(0)]
		public unsafe virtual string GetClassName(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_GetClassName_Public_Abstract_Virtual_New_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0003B91C File Offset: 0x00039B1C
		[CallerCount(0)]
		public unsafe virtual Type GetType(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_GetType_Public_Abstract_Virtual_New_Type_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0003B994 File Offset: 0x00039B94
		[CallerCount(0)]
		public unsafe virtual bool IsTypeValid(string className, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_IsTypeValid_Public_Abstract_Virtual_New_Boolean_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0003BA20 File Offset: 0x00039C20
		[CallerCount(0)]
		public unsafe virtual void RegisterSubclass(Type t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_RegisterSubclass_Public_Abstract_Virtual_New_Void_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0003BA84 File Offset: 0x00039C84
		[CallerCount(0)]
		public unsafe virtual void UnregisterSubclass(Type t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_UnregisterSubclass_Public_Abstract_Virtual_New_Void_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0003BAE8 File Offset: 0x00039CE8
		[CallerCount(0)]
		public unsafe virtual void AddRegisterHook(Type t, Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_AddRegisterHook_Public_Abstract_Virtual_New_Void_Type_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0003BB64 File Offset: 0x00039D64
		[CallerCount(0)]
		public unsafe virtual ParseObject Instantiate(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_Instantiate_Public_Abstract_Virtual_New_ParseObject_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0003BBDC File Offset: 0x00039DDC
		[CallerCount(0)]
		public unsafe virtual IDictionary<string, string> GetPropertyMappings(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectSubclassingController.NativeMethodInfoPtr_GetPropertyMappings_Public_Abstract_Virtual_New_IDictionary_2_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0003BC54 File Offset: 0x00039E54
		// Note: this type is marked as 'beforefieldinit'.
		static IObjectSubclassingController()
		{
			Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IObjectSubclassingController");
			IObjectSubclassingController.NativeMethodInfoPtr_GetClassName_Public_Abstract_Virtual_New_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664661);
			IObjectSubclassingController.NativeMethodInfoPtr_GetType_Public_Abstract_Virtual_New_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664662);
			IObjectSubclassingController.NativeMethodInfoPtr_IsTypeValid_Public_Abstract_Virtual_New_Boolean_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664663);
			IObjectSubclassingController.NativeMethodInfoPtr_RegisterSubclass_Public_Abstract_Virtual_New_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664664);
			IObjectSubclassingController.NativeMethodInfoPtr_UnregisterSubclass_Public_Abstract_Virtual_New_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664665);
			IObjectSubclassingController.NativeMethodInfoPtr_AddRegisterHook_Public_Abstract_Virtual_New_Void_Type_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664666);
			IObjectSubclassingController.NativeMethodInfoPtr_Instantiate_Public_Abstract_Virtual_New_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664667);
			IObjectSubclassingController.NativeMethodInfoPtr_GetPropertyMappings_Public_Abstract_Virtual_New_IDictionary_2_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectSubclassingController>.NativeClassPtr, 100664668);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000072A0 File Offset: 0x000054A0
		public IObjectSubclassingController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeMethodInfoPtr_GetClassName_Public_Abstract_Virtual_New_String_Type_0;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Public_Abstract_Virtual_New_Type_String_0;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeValid_Public_Abstract_Virtual_New_Boolean_String_Type_0;

		// Token: 0x040007B4 RID: 1972
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSubclass_Public_Abstract_Virtual_New_Void_Type_0;

		// Token: 0x040007B5 RID: 1973
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterSubclass_Public_Abstract_Virtual_New_Void_Type_0;

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeMethodInfoPtr_AddRegisterHook_Public_Abstract_Virtual_New_Void_Type_Action_0;

		// Token: 0x040007B7 RID: 1975
		private static readonly IntPtr NativeMethodInfoPtr_Instantiate_Public_Abstract_Virtual_New_ParseObject_String_0;

		// Token: 0x040007B8 RID: 1976
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyMappings_Public_Abstract_Virtual_New_IDictionary_2_String_String_String_0;
	}
}
