using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001D1 RID: 465
	public sealed class ArraySliceDebugView<T> : Object where T : new()
	{
		// Token: 0x06001F7A RID: 8058 RVA: 0x000879F0 File Offset: 0x00085BF0
		[CallerCount(0)]
		public unsafe ArraySliceDebugView(ArraySlice<T> slice)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArraySliceDebugView<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(slice));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArraySliceDebugView<T>.NativeMethodInfoPtr__ctor_Public_Void_ArraySlice_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06001F7B RID: 8059 RVA: 0x00087A58 File Offset: 0x00085C58
		public unsafe Il2CppArrayBase<T> Items
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArraySliceDebugView<T>.NativeMethodInfoPtr_get_Items_Public_get_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x00087AA4 File Offset: 0x00085CA4
		// Note: this type is marked as 'beforefieldinit'.
		static ArraySliceDebugView()
		{
			Il2CppClassPointerStore<ArraySliceDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "ArraySliceDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArraySliceDebugView<T>>.NativeClassPtr);
			ArraySliceDebugView<T>.NativeFieldInfoPtr_m_Slice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArraySliceDebugView<T>>.NativeClassPtr, "m_Slice");
			ArraySliceDebugView<T>.NativeMethodInfoPtr__ctor_Public_Void_ArraySlice_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArraySliceDebugView<T>>.NativeClassPtr, 100665963);
			ArraySliceDebugView<T>.NativeMethodInfoPtr_get_Items_Public_get_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArraySliceDebugView<T>>.NativeClassPtr, 100665964);
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ArraySliceDebugView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x00087B4C File Offset: 0x00085D4C
		// (set) Token: 0x06001F7F RID: 8063 RVA: 0x00087B7E File Offset: 0x00085D7E
		public ArraySlice<T> m_Slice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArraySliceDebugView<T>.NativeFieldInfoPtr_m_Slice);
				return new ArraySlice<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ArraySlice<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArraySliceDebugView<T>.NativeFieldInfoPtr_m_Slice), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ArraySlice<T>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040015EF RID: 5615
		private static readonly IntPtr NativeFieldInfoPtr_m_Slice;

		// Token: 0x040015F0 RID: 5616
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ArraySlice_1_T_0;

		// Token: 0x040015F1 RID: 5617
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Public_get_Il2CppArrayBase_1_T_0;
	}
}
