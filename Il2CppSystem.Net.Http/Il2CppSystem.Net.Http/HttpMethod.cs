using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x02000017 RID: 23
	public class HttpMethod : Object
	{
		// Token: 0x06000154 RID: 340 RVA: 0x00007C34 File Offset: 0x00005E34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1128376, RefRangeEnd = 1128377, XrefRangeStart = 1128365, XrefRangeEnd = 1128376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpMethod(string method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpMethod.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00007C98 File Offset: 0x00005E98
		public unsafe static HttpMethod Get
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128377, XrefRangeEnd = 1128381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpMethod.NativeMethodInfoPtr_get_Get_Public_Static_get_HttpMethod_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr3) : null;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00007CE0 File Offset: 0x00005EE0
		public unsafe string Method
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpMethod.NativeMethodInfoPtr_get_Method_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00007D2C File Offset: 0x00005F2C
		public unsafe static HttpMethod Post
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128381, XrefRangeEnd = 1128385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpMethod.NativeMethodInfoPtr_get_Post_Public_Static_get_HttpMethod_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr3) : null;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00007D74 File Offset: 0x00005F74
		public unsafe static HttpMethod Put
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128385, XrefRangeEnd = 1128389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpMethod.NativeMethodInfoPtr_get_Put_Public_Static_get_HttpMethod_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr3) : null;
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00007DBC File Offset: 0x00005FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128389, XrefRangeEnd = 1128390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(HttpMethod left, HttpMethod right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpMethod.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_HttpMethod_HttpMethod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00007E2C File Offset: 0x0000602C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128390, XrefRangeEnd = 1128392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(HttpMethod other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpMethod.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HttpMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00007E94 File Offset: 0x00006094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128392, XrefRangeEnd = 1128395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpMethod.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00007F08 File Offset: 0x00006108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpMethod.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007F64 File Offset: 0x00006164
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HttpMethod.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00007FBC File Offset: 0x000061BC
		// Note: this type is marked as 'beforefieldinit'.
		static HttpMethod()
		{
			Il2CppClassPointerStore<HttpMethod>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "HttpMethod");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr);
			HttpMethod.NativeFieldInfoPtr_delete_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "delete_method");
			HttpMethod.NativeFieldInfoPtr_get_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "get_method");
			HttpMethod.NativeFieldInfoPtr_head_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "head_method");
			HttpMethod.NativeFieldInfoPtr_options_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "options_method");
			HttpMethod.NativeFieldInfoPtr_post_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "post_method");
			HttpMethod.NativeFieldInfoPtr_put_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "put_method");
			HttpMethod.NativeFieldInfoPtr_trace_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "trace_method");
			HttpMethod.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, "method");
			HttpMethod.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663400);
			HttpMethod.NativeMethodInfoPtr_get_Get_Public_Static_get_HttpMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663401);
			HttpMethod.NativeMethodInfoPtr_get_Method_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663402);
			HttpMethod.NativeMethodInfoPtr_get_Post_Public_Static_get_HttpMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663403);
			HttpMethod.NativeMethodInfoPtr_get_Put_Public_Static_get_HttpMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663404);
			HttpMethod.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_HttpMethod_HttpMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663405);
			HttpMethod.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HttpMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663406);
			HttpMethod.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663407);
			HttpMethod.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663408);
			HttpMethod.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpMethod>.NativeClassPtr, 100663409);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002823 File Offset: 0x00000A23
		public HttpMethod(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00008154 File Offset: 0x00006354
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000817F File Offset: 0x0000637F
		public unsafe static HttpMethod delete_method
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpMethod.NativeFieldInfoPtr_delete_method, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpMethod.NativeFieldInfoPtr_delete_method, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00008194 File Offset: 0x00006394
		// (set) Token: 0x06000163 RID: 355 RVA: 0x000081BF File Offset: 0x000063BF
		public unsafe static HttpMethod get_method
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpMethod.NativeFieldInfoPtr_get_method, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpMethod.NativeFieldInfoPtr_get_method, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000081D4 File Offset: 0x000063D4
		// (set) Token: 0x06000165 RID: 357 RVA: 0x000081FF File Offset: 0x000063FF
		public unsafe static HttpMethod head_method
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpMethod.NativeFieldInfoPtr_head_method, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpMethod.NativeFieldInfoPtr_head_method, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00008214 File Offset: 0x00006414
		// (set) Token: 0x06000167 RID: 359 RVA: 0x0000823F File Offset: 0x0000643F
		public unsafe static HttpMethod options_method
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpMethod.NativeFieldInfoPtr_options_method, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpMethod.NativeFieldInfoPtr_options_method, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00008254 File Offset: 0x00006454
		// (set) Token: 0x06000169 RID: 361 RVA: 0x0000827F File Offset: 0x0000647F
		public unsafe static HttpMethod post_method
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpMethod.NativeFieldInfoPtr_post_method, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpMethod.NativeFieldInfoPtr_post_method, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00008294 File Offset: 0x00006494
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000082BF File Offset: 0x000064BF
		public unsafe static HttpMethod put_method
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpMethod.NativeFieldInfoPtr_put_method, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpMethod.NativeFieldInfoPtr_put_method, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000082D4 File Offset: 0x000064D4
		// (set) Token: 0x0600016D RID: 365 RVA: 0x000082FF File Offset: 0x000064FF
		public unsafe static HttpMethod trace_method
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpMethod.NativeFieldInfoPtr_trace_method, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpMethod>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpMethod.NativeFieldInfoPtr_trace_method, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00008314 File Offset: 0x00006514
		// (set) Token: 0x0600016F RID: 367 RVA: 0x0000833D File Offset: 0x0000653D
		public unsafe string method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpMethod.NativeFieldInfoPtr_method);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpMethod.NativeFieldInfoPtr_method), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr_delete_method;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr_get_method;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeFieldInfoPtr_head_method;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr_options_method;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr_post_method;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr_put_method;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_trace_method;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_method;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_get_Get_Public_Static_get_HttpMethod_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_get_String_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_get_Post_Public_Static_get_HttpMethod_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_get_Put_Public_Static_get_HttpMethod_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_HttpMethod_HttpMethod_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_HttpMethod_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
