using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Function.Graph
{
	// Token: 0x02000051 RID: 81
	public sealed class GraphResponse<T> : Object
	{
		// Token: 0x0600033D RID: 829 RVA: 0x0000DC4C File Offset: 0x0000BE4C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphResponse()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphResponse<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000DC98 File Offset: 0x0000BE98
		// Note: this type is marked as 'beforefieldinit'.
		static GraphResponse()
		{
			Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Graph", "GraphResponse`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr);
			GraphResponse<T>.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, "data");
			GraphResponse<T>.NativeFieldInfoPtr_errors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, "errors");
			GraphResponse<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, 100663435);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x000025B8 File Offset: 0x000007B8
		public GraphResponse(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000DD40 File Offset: 0x0000BF40
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0000DD74 File Offset: 0x0000BF74
		public unsafe Dictionary<string, T> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphResponse<T>.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphResponse<T>.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000DD9C File Offset: 0x0000BF9C
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0000DDD0 File Offset: 0x0000BFD0
		public unsafe Il2CppReferenceArray<GraphResponse<T>.Error> errors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphResponse<T>.NativeFieldInfoPtr_errors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GraphResponse<T>.Error>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphResponse<T>.NativeFieldInfoPtr_errors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeFieldInfoPtr_errors;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000052 RID: 82
		public sealed class Error : Object
		{
			// Token: 0x06000344 RID: 836 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Error()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphResponse<T>.Error.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000345 RID: 837 RVA: 0x0000DE44 File Offset: 0x0000C044
			// Note: this type is marked as 'beforefieldinit'.
			static Error()
			{
				Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, "Error"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr);
				GraphResponse<T>.Error.NativeFieldInfoPtr_message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr, "message");
				GraphResponse<T>.Error.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr, 100663436);
			}

			// Token: 0x06000346 RID: 838 RVA: 0x000025B8 File Offset: 0x000007B8
			public Error(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x06000347 RID: 839 RVA: 0x0000DED4 File Offset: 0x0000C0D4
			// (set) Token: 0x06000348 RID: 840 RVA: 0x0000DEFD File Offset: 0x0000C0FD
			public unsafe string message
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphResponse<T>.Error.NativeFieldInfoPtr_message);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphResponse<T>.Error.NativeFieldInfoPtr_message), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040001C4 RID: 452
			private static readonly IntPtr NativeFieldInfoPtr_message;

			// Token: 0x040001C5 RID: 453
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
