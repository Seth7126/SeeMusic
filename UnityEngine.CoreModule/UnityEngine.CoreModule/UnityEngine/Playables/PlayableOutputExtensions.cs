using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Playables
{
	// Token: 0x02000978 RID: 2424
	public static class PlayableOutputExtensions : Object
	{
		// Token: 0x0600338D RID: 13197 RVA: 0x000A7088 File Offset: 0x000A5288
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846025, RefRangeEnd = 846026, XrefRangeStart = 846017, XrefRangeEnd = 846025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetReferenceObject<U>(this U output, Object value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_SetReferenceObject_Public_Static_Void_U_Object_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x000A7128 File Offset: 0x000A5328
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846034, RefRangeEnd = 846035, XrefRangeStart = 846026, XrefRangeEnd = 846034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetUserData<U>(this U output, Object value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_SetUserData_Public_Static_Void_U_Object_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x000A71C8 File Offset: 0x000A53C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846041, RefRangeEnd = 846044, XrefRangeStart = 846035, XrefRangeEnd = 846041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Playable GetSourcePlayable<U>(this U output) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_GetSourcePlayable_Public_Static_Playable_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x000A7260 File Offset: 0x000A5460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846056, RefRangeEnd = 846057, XrefRangeStart = 846044, XrefRangeEnd = 846056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSourcePlayable<U, V>(this U output, V value, int port) where U : new() where V : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(V).IsValueType)
			{
				V v = value;
				intPtr2 = ((v is string) ? IL2CPP.ManagedStringToIl2Cpp(v as string) : IL2CPP.Il2CppObjectBaseToPtr(v as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_SetSourcePlayable_Public_Static_Void_U_V_Int32_0<U, V>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x000A7354 File Offset: 0x000A5554
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846062, RefRangeEnd = 846065, XrefRangeStart = 846057, XrefRangeEnd = 846062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSourceOutputPort<U>(this U output) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_GetSourceOutputPort_Public_Static_Int32_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x000A73EC File Offset: 0x000A55EC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 846070, RefRangeEnd = 846074, XrefRangeStart = 846065, XrefRangeEnd = 846070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetWeight<U>(this U output, float value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_SetWeight_Public_Static_Void_U_Single_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x000A7488 File Offset: 0x000A5688
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 846086, RefRangeEnd = 846090, XrefRangeStart = 846074, XrefRangeEnd = 846086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushNotification<U>(this U output, Playable origin, INotification notification, Object context = null) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(notification);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_PushNotification_Public_Static_Void_U_Playable_INotification_Object_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x000A7554 File Offset: 0x000A5754
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846098, RefRangeEnd = 846099, XrefRangeStart = 846090, XrefRangeEnd = 846098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddNotificationReceiver<U>(this U output, INotificationReceiver receiver) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = output;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref output;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(receiver);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableOutputExtensions.MethodInfoStoreGeneric_AddNotificationReceiver_Public_Static_Void_U_INotificationReceiver_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x000A75F4 File Offset: 0x000A57F4
		// Note: this type is marked as 'beforefieldinit'.
		static PlayableOutputExtensions()
		{
			Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "PlayableOutputExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr);
			PlayableOutputExtensions.NativeMethodInfoPtr_SetReferenceObject_Public_Static_Void_U_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667124);
			PlayableOutputExtensions.NativeMethodInfoPtr_SetUserData_Public_Static_Void_U_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667125);
			PlayableOutputExtensions.NativeMethodInfoPtr_GetSourcePlayable_Public_Static_Playable_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667126);
			PlayableOutputExtensions.NativeMethodInfoPtr_SetSourcePlayable_Public_Static_Void_U_V_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667127);
			PlayableOutputExtensions.NativeMethodInfoPtr_GetSourceOutputPort_Public_Static_Int32_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667128);
			PlayableOutputExtensions.NativeMethodInfoPtr_SetWeight_Public_Static_Void_U_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667129);
			PlayableOutputExtensions.NativeMethodInfoPtr_PushNotification_Public_Static_Void_U_Playable_INotification_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667130);
			PlayableOutputExtensions.NativeMethodInfoPtr_AddNotificationReceiver_Public_Static_Void_U_INotificationReceiver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr, 100667131);
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PlayableOutputExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040020B3 RID: 8371
		private static readonly IntPtr NativeMethodInfoPtr_SetReferenceObject_Public_Static_Void_U_Object_0;

		// Token: 0x040020B4 RID: 8372
		private static readonly IntPtr NativeMethodInfoPtr_SetUserData_Public_Static_Void_U_Object_0;

		// Token: 0x040020B5 RID: 8373
		private static readonly IntPtr NativeMethodInfoPtr_GetSourcePlayable_Public_Static_Playable_U_0;

		// Token: 0x040020B6 RID: 8374
		private static readonly IntPtr NativeMethodInfoPtr_SetSourcePlayable_Public_Static_Void_U_V_Int32_0;

		// Token: 0x040020B7 RID: 8375
		private static readonly IntPtr NativeMethodInfoPtr_GetSourceOutputPort_Public_Static_Int32_U_0;

		// Token: 0x040020B8 RID: 8376
		private static readonly IntPtr NativeMethodInfoPtr_SetWeight_Public_Static_Void_U_Single_0;

		// Token: 0x040020B9 RID: 8377
		private static readonly IntPtr NativeMethodInfoPtr_PushNotification_Public_Static_Void_U_Playable_INotification_Object_0;

		// Token: 0x040020BA RID: 8378
		private static readonly IntPtr NativeMethodInfoPtr_AddNotificationReceiver_Public_Static_Void_U_INotificationReceiver_0;

		// Token: 0x02000979 RID: 2425
		private sealed class MethodInfoStoreGeneric_SetReferenceObject_Public_Static_Void_U_Object_0<U>
		{
			// Token: 0x040020BB RID: 8379
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_SetReferenceObject_Public_Static_Void_U_Object_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200097A RID: 2426
		private sealed class MethodInfoStoreGeneric_SetUserData_Public_Static_Void_U_Object_0<U>
		{
			// Token: 0x040020BC RID: 8380
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_SetUserData_Public_Static_Void_U_Object_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200097B RID: 2427
		private sealed class MethodInfoStoreGeneric_GetSourcePlayable_Public_Static_Playable_U_0<U>
		{
			// Token: 0x040020BD RID: 8381
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_GetSourcePlayable_Public_Static_Playable_U_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200097C RID: 2428
		private sealed class MethodInfoStoreGeneric_SetSourcePlayable_Public_Static_Void_U_V_Int32_0<U, V>
		{
			// Token: 0x040020BE RID: 8382
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_SetSourcePlayable_Public_Static_Void_U_V_Int32_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<V>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200097D RID: 2429
		private sealed class MethodInfoStoreGeneric_GetSourceOutputPort_Public_Static_Int32_U_0<U>
		{
			// Token: 0x040020BF RID: 8383
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_GetSourceOutputPort_Public_Static_Int32_U_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200097E RID: 2430
		private sealed class MethodInfoStoreGeneric_SetWeight_Public_Static_Void_U_Single_0<U>
		{
			// Token: 0x040020C0 RID: 8384
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_SetWeight_Public_Static_Void_U_Single_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200097F RID: 2431
		private sealed class MethodInfoStoreGeneric_PushNotification_Public_Static_Void_U_Playable_INotification_Object_0<U>
		{
			// Token: 0x040020C1 RID: 8385
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_PushNotification_Public_Static_Void_U_Playable_INotification_Object_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000980 RID: 2432
		private sealed class MethodInfoStoreGeneric_AddNotificationReceiver_Public_Static_Void_U_INotificationReceiver_0<U>
		{
			// Token: 0x040020C2 RID: 8386
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputExtensions.NativeMethodInfoPtr_AddNotificationReceiver_Public_Static_Void_U_INotificationReceiver_0, Il2CppClassPointerStore<PlayableOutputExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}
	}
}
