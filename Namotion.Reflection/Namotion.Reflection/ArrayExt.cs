using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x02000017 RID: 23
	public static class ArrayExt : Object
	{
		// Token: 0x060000DE RID: 222 RVA: 0x000062FC File Offset: 0x000044FC
		[CallerCount(347)]
		[CachedScanResults(RefRangeStart = 849931, RefRangeEnd = 850278, XrefRangeStart = 849931, XrefRangeEnd = 850278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Empty<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayExt.MethodInfoStoreGeneric_Empty_Public_Static_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006338 File Offset: 0x00004538
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayExt()
		{
			Il2CppClassPointerStore<ArrayExt>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ArrayExt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayExt>.NativeClassPtr);
			ArrayExt.NativeMethodInfoPtr_Empty_Public_Static_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayExt>.NativeClassPtr, 100663395);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002BBC File Offset: 0x00000DBC
		public ArrayExt(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_Empty_Public_Static_Il2CppArrayBase_1_T_0;

		// Token: 0x02000018 RID: 24
		public static class EmptyHolder<T> : Object
		{
			// Token: 0x060000E1 RID: 225 RVA: 0x00006374 File Offset: 0x00004574
			// Note: this type is marked as 'beforefieldinit'.
			static EmptyHolder()
			{
				Il2CppClassPointerStore<ArrayExt.EmptyHolder<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ArrayExt>.NativeClassPtr, "EmptyHolder`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayExt.EmptyHolder<T>>.NativeClassPtr);
				ArrayExt.EmptyHolder<T>.NativeFieldInfoPtr__empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayExt.EmptyHolder<T>>.NativeClassPtr, "_empty");
			}

			// Token: 0x060000E2 RID: 226 RVA: 0x00002BBC File Offset: 0x00000DBC
			public EmptyHolder(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060000E3 RID: 227 RVA: 0x000063F0 File Offset: 0x000045F0
			// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006410 File Offset: 0x00004610
			public unsafe static Il2CppArrayBase<T> _empty
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ArrayExt.EmptyHolder<T>.NativeFieldInfoPtr__empty, (void*)(&intPtr));
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ArrayExt.EmptyHolder<T>.NativeFieldInfoPtr__empty, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000094 RID: 148
			private static readonly IntPtr NativeFieldInfoPtr__empty;
		}

		// Token: 0x02000019 RID: 25
		private sealed class MethodInfoStoreGeneric_Empty_Public_Static_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000095 RID: 149
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ArrayExt.NativeMethodInfoPtr_Empty_Public_Static_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<ArrayExt>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
