using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000CE RID: 206
	public class IReferenceResolver : Il2CppObjectBase
	{
		// Token: 0x0600092A RID: 2346 RVA: 0x00032CA0 File Offset: 0x00030EA0
		[CallerCount(0)]
		public unsafe virtual Object ResolveReference(Object context, string reference)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(reference);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReferenceResolver.NativeMethodInfoPtr_ResolveReference_Public_Abstract_Virtual_New_Object_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00032D30 File Offset: 0x00030F30
		[CallerCount(0)]
		public unsafe virtual string GetReference(Object context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReferenceResolver.NativeMethodInfoPtr_GetReference_Public_Abstract_Virtual_New_String_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00032DB8 File Offset: 0x00030FB8
		[CallerCount(0)]
		public unsafe virtual bool IsReferenced(Object context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReferenceResolver.NativeMethodInfoPtr_IsReferenced_Public_Abstract_Virtual_New_Boolean_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00032E44 File Offset: 0x00031044
		[CallerCount(0)]
		public unsafe virtual void AddReference(Object context, string reference, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(reference);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReferenceResolver.NativeMethodInfoPtr_AddReference_Public_Abstract_Virtual_New_Void_Object_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00032ED8 File Offset: 0x000310D8
		// Note: this type is marked as 'beforefieldinit'.
		static IReferenceResolver()
		{
			Il2CppClassPointerStore<IReferenceResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "IReferenceResolver");
			IReferenceResolver.NativeMethodInfoPtr_ResolveReference_Public_Abstract_Virtual_New_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReferenceResolver>.NativeClassPtr, 100664455);
			IReferenceResolver.NativeMethodInfoPtr_GetReference_Public_Abstract_Virtual_New_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReferenceResolver>.NativeClassPtr, 100664456);
			IReferenceResolver.NativeMethodInfoPtr_IsReferenced_Public_Abstract_Virtual_New_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReferenceResolver>.NativeClassPtr, 100664457);
			IReferenceResolver.NativeMethodInfoPtr_AddReference_Public_Abstract_Virtual_New_Void_Object_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReferenceResolver>.NativeClassPtr, 100664458);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00002D91 File Offset: 0x00000F91
		public IReferenceResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_ResolveReference_Public_Abstract_Virtual_New_Object_Object_String_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr_GetReference_Public_Abstract_Virtual_New_String_Object_Object_0;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeMethodInfoPtr_IsReferenced_Public_Abstract_Virtual_New_Boolean_Object_Object_0;

		// Token: 0x04000711 RID: 1809
		private static readonly IntPtr NativeMethodInfoPtr_AddReference_Public_Abstract_Virtual_New_Void_Object_String_Object_0;
	}
}
