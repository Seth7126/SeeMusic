using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace NatML.API.Graph
{
	// Token: 0x0200006E RID: 110
	public sealed class GraphResponse<T> : Object
	{
		// Token: 0x0600052C RID: 1324 RVA: 0x00017EE0 File Offset: 0x000160E0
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

		// Token: 0x0600052D RID: 1325 RVA: 0x00017F2C File Offset: 0x0001612C
		// Note: this type is marked as 'beforefieldinit'.
		static GraphResponse()
		{
			Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Graph", "GraphResponse`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr);
			GraphResponse<T>.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, "data");
			GraphResponse<T>.NativeFieldInfoPtr_errors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, "errors");
			GraphResponse<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, 100663688);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00002833 File Offset: 0x00000A33
		public GraphResponse(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00017FD4 File Offset: 0x000161D4
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00018008 File Offset: 0x00016208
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00018030 File Offset: 0x00016230
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00018064 File Offset: 0x00016264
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

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeFieldInfoPtr_errors;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200006F RID: 111
		public sealed class Error : Object
		{
			// Token: 0x06000533 RID: 1331 RVA: 0x0001808C File Offset: 0x0001628C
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

			// Token: 0x06000534 RID: 1332 RVA: 0x000180D8 File Offset: 0x000162D8
			// Note: this type is marked as 'beforefieldinit'.
			static Error()
			{
				Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GraphResponse<T>>.NativeClassPtr, "Error"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr);
				GraphResponse<T>.Error.NativeFieldInfoPtr_message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr, "message");
				GraphResponse<T>.Error.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphResponse<T>.Error>.NativeClassPtr, 100663689);
			}

			// Token: 0x06000535 RID: 1333 RVA: 0x00002833 File Offset: 0x00000A33
			public Error(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000194 RID: 404
			// (get) Token: 0x06000536 RID: 1334 RVA: 0x00018168 File Offset: 0x00016368
			// (set) Token: 0x06000537 RID: 1335 RVA: 0x00018191 File Offset: 0x00016391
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

			// Token: 0x04000323 RID: 803
			private static readonly IntPtr NativeFieldInfoPtr_message;

			// Token: 0x04000324 RID: 804
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
