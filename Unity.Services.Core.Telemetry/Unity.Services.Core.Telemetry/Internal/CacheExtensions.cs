using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000027 RID: 39
	public static class CacheExtensions : Object
	{
		// Token: 0x06000138 RID: 312 RVA: 0x000078B4 File Offset: 0x00005AB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1169098, RefRangeEnd = 1169099, XrefRangeStart = 1169092, XrefRangeEnd = 1169098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEmpty<TPayload>(this CachedPayload<TPayload> self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheExtensions.MethodInfoStoreGeneric_IsEmpty_Public_Static_Boolean_CachedPayload_1_TPayload_0<TPayload>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000790C File Offset: 0x00005B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169099, XrefRangeEnd = 1169107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddRangeFrom(this CachedPayload<DiagnosticsPayload> self, CachedPayload<DiagnosticsPayload> payload)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(payload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheExtensions.NativeMethodInfoPtr_AddRangeFrom_Public_Static_Void_CachedPayload_1_DiagnosticsPayload_CachedPayload_1_DiagnosticsPayload_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007970 File Offset: 0x00005B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169107, XrefRangeEnd = 1169113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Add<TPayload>(this CachedPayload<TPayload> self, ITelemetryEvent telemetryEvent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheExtensions.MethodInfoStoreGeneric_Add_Public_Static_Void_CachedPayload_1_TPayload_ITelemetryEvent_0<TPayload>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000079D4 File Offset: 0x00005BD4
		// Note: this type is marked as 'beforefieldinit'.
		static CacheExtensions()
		{
			Il2CppClassPointerStore<CacheExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "CacheExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CacheExtensions>.NativeClassPtr);
			CacheExtensions.NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheExtensions>.NativeClassPtr, 100663408);
			CacheExtensions.NativeMethodInfoPtr_AddRangeFrom_Public_Static_Void_CachedPayload_1_DiagnosticsPayload_CachedPayload_1_DiagnosticsPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheExtensions>.NativeClassPtr, 100663409);
			CacheExtensions.NativeMethodInfoPtr_Add_Public_Static_Void_CachedPayload_1_TPayload_ITelemetryEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheExtensions>.NativeClassPtr, 100663410);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000022DB File Offset: 0x000004DB
		public CacheExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_CachedPayload_1_TPayload_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_AddRangeFrom_Public_Static_Void_CachedPayload_1_DiagnosticsPayload_CachedPayload_1_DiagnosticsPayload_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Void_CachedPayload_1_TPayload_ITelemetryEvent_0;

		// Token: 0x02000028 RID: 40
		private sealed class MethodInfoStoreGeneric_IsEmpty_Public_Static_Boolean_CachedPayload_1_TPayload_0<TPayload>
		{
			// Token: 0x040000BD RID: 189
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CacheExtensions.NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_CachedPayload_1_TPayload_0, Il2CppClassPointerStore<CacheExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) }))));
		}

		// Token: 0x02000029 RID: 41
		private sealed class MethodInfoStoreGeneric_Add_Public_Static_Void_CachedPayload_1_TPayload_ITelemetryEvent_0<TPayload>
		{
			// Token: 0x040000BE RID: 190
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CacheExtensions.NativeMethodInfoPtr_Add_Public_Static_Void_CachedPayload_1_TPayload_ITelemetryEvent_0, Il2CppClassPointerStore<CacheExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) }))));
		}
	}
}
