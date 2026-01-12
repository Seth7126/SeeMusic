using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace ForieroEngine
{
	// Token: 0x02000046 RID: 70
	public static class Instances : global::Il2CppSystem.Object
	{
		// Token: 0x06000321 RID: 801 RVA: 0x0000ECD0 File Offset: 0x0000CED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115922, XrefRangeEnd = 1115967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Instance<T>(string name, string assetPath = "") where T : ScriptableObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(assetPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Instances.MethodInfoStoreGeneric_Instance_Public_Static_T_String_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000ED40 File Offset: 0x0000CF40
		// Note: this type is marked as 'beforefieldinit'.
		static Instances()
		{
			Il2CppClassPointerStore<Instances>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine", "Instances");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Instances>.NativeClassPtr);
			Instances.NativeFieldInfoPtr_instances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Instances>.NativeClassPtr, "instances");
			Instances.NativeMethodInfoPtr_Instance_Public_Static_T_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Instances>.NativeClassPtr, 100663597);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00004557 File Offset: 0x00002757
		public Instances(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000ED98 File Offset: 0x0000CF98
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000EDC3 File Offset: 0x0000CFC3
		public unsafe static Dictionary<string, global::Il2CppSystem.Object> instances
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Instances.NativeFieldInfoPtr_instances, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, global::Il2CppSystem.Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Instances.NativeFieldInfoPtr_instances, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeFieldInfoPtr_instances;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeMethodInfoPtr_Instance_Public_Static_T_String_String_0;

		// Token: 0x02000047 RID: 71
		private sealed class MethodInfoStoreGeneric_Instance_Public_Static_T_String_String_0<T>
		{
			// Token: 0x04000215 RID: 533
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Instances.NativeMethodInfoPtr_Instance_Public_Static_T_String_String_0, Il2CppClassPointerStore<Instances>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
