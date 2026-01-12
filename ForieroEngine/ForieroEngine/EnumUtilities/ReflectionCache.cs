using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace ForieroEngine.EnumUtilities
{
	// Token: 0x0200009F RID: 159
	public static class ReflectionCache<T> : Object where T : new()
	{
		// Token: 0x0600045E RID: 1118 RVA: 0x000150C4 File Offset: 0x000132C4
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionCache()
		{
			Il2CppClassPointerStore<ReflectionCache<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.EnumUtilities", "ReflectionCache`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			ReflectionCache<T>.NativeFieldInfoPtr_Fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionCache<T>>.NativeClassPtr, "Fields");
			ReflectionCache<T>.NativeFieldInfoPtr_FieldValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionCache<T>>.NativeClassPtr, "FieldValues");
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00004557 File Offset: 0x00002757
		public ReflectionCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00015150 File Offset: 0x00013350
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0001517B File Offset: 0x0001337B
		public unsafe static Il2CppReferenceArray<FieldInfo> Fields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionCache<T>.NativeFieldInfoPtr_Fields, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FieldInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionCache<T>.NativeFieldInfoPtr_Fields, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00015190 File Offset: 0x00013390
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000151B0 File Offset: 0x000133B0
		public unsafe static Il2CppArrayBase<T> FieldValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionCache<T>.NativeFieldInfoPtr_FieldValues, (void*)(&intPtr));
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionCache<T>.NativeFieldInfoPtr_FieldValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_Fields;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_FieldValues;
	}
}
