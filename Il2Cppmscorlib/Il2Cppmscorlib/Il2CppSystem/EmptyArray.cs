using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x02000201 RID: 513
	public static class EmptyArray<T> : Object
	{
		// Token: 0x060019D1 RID: 6609 RVA: 0x0009CF74 File Offset: 0x0009B174
		// Note: this type is marked as 'beforefieldinit'.
		static EmptyArray()
		{
			Il2CppClassPointerStore<EmptyArray<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "EmptyArray`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EmptyArray<T>>.NativeClassPtr);
			EmptyArray<T>.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EmptyArray<T>>.NativeClassPtr, "Value");
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x0000215C File Offset: 0x0000035C
		public EmptyArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x0009CFF4 File Offset: 0x0009B1F4
		// (set) Token: 0x060019D4 RID: 6612 RVA: 0x0009D014 File Offset: 0x0009B214
		public unsafe static Il2CppArrayBase<T> Value
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EmptyArray<T>.NativeFieldInfoPtr_Value, (void*)(&intPtr));
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EmptyArray<T>.NativeFieldInfoPtr_Value, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040017E6 RID: 6118
		private static readonly IntPtr NativeFieldInfoPtr_Value;
	}
}
