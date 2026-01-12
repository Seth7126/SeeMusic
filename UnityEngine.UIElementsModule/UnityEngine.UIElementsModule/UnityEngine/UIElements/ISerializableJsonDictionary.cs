using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x02000042 RID: 66
	public class ISerializableJsonDictionary : Il2CppObjectBase
	{
		// Token: 0x060002ED RID: 749 RVA: 0x0000F20C File Offset: 0x0000D40C
		[CallerCount(0)]
		public unsafe virtual void Set<T>(string key, T value) where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISerializableJsonDictionary.MethodInfoStoreGeneric_Set_Public_Abstract_Virtual_New_Void_String_T_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000F2C8 File Offset: 0x0000D4C8
		[CallerCount(0)]
		public unsafe virtual void Overwrite(Object obj, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISerializableJsonDictionary.NativeMethodInfoPtr_Overwrite_Public_Abstract_Virtual_New_Void_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000F344 File Offset: 0x0000D544
		[CallerCount(0)]
		public unsafe virtual bool ContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISerializableJsonDictionary.NativeMethodInfoPtr_ContainsKey_Public_Abstract_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		// Note: this type is marked as 'beforefieldinit'.
		static ISerializableJsonDictionary()
		{
			Il2CppClassPointerStore<ISerializableJsonDictionary>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ISerializableJsonDictionary");
			ISerializableJsonDictionary.NativeMethodInfoPtr_Set_Public_Abstract_Virtual_New_Void_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISerializableJsonDictionary>.NativeClassPtr, 100663610);
			ISerializableJsonDictionary.NativeMethodInfoPtr_Overwrite_Public_Abstract_Virtual_New_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISerializableJsonDictionary>.NativeClassPtr, 100663611);
			ISerializableJsonDictionary.NativeMethodInfoPtr_ContainsKey_Public_Abstract_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISerializableJsonDictionary>.NativeClassPtr, 100663612);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ISerializableJsonDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Abstract_Virtual_New_Void_String_T_0;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeMethodInfoPtr_Overwrite_Public_Abstract_Virtual_New_Void_Object_String_0;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Abstract_Virtual_New_Boolean_String_0;

		// Token: 0x02000043 RID: 67
		private sealed class MethodInfoStoreGeneric_Set_Public_Abstract_Virtual_New_Void_String_T_0<T>
		{
			// Token: 0x040001F3 RID: 499
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ISerializableJsonDictionary.NativeMethodInfoPtr_Set_Public_Abstract_Virtual_New_Void_String_T_0, Il2CppClassPointerStore<ISerializableJsonDictionary>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
