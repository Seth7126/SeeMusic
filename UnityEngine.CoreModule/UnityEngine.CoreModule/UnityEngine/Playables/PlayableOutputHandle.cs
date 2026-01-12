using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Playables
{
	// Token: 0x02000981 RID: 2433
	[StructLayout(2)]
	public struct PlayableOutputHandle
	{
		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x0600339F RID: 13215 RVA: 0x000A7974 File Offset: 0x000A5B74
		public unsafe static PlayableOutputHandle Null
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 846103, RefRangeEnd = 846105, XrefRangeStart = 846099, XrefRangeEnd = 846103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_get_Null_Public_Static_get_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x000A79B8 File Offset: 0x000A5BB8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 846113, RefRangeEnd = 846118, XrefRangeStart = 846105, XrefRangeEnd = 846113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPlayableOutputOfType<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.MethodInfoStoreGeneric_IsPlayableOutputOfType_Internal_Boolean_0<T>.Pointer, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x000A79FC File Offset: 0x000A5BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x000A7A40 File Offset: 0x000A5C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846118, XrefRangeEnd = 846122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_PlayableOutputHandle_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x000A7AA8 File Offset: 0x000A5CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846122, XrefRangeEnd = 846131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x000A7B00 File Offset: 0x000A5D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846131, XrefRangeEnd = 846135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(PlayableOutputHandle other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033A5 RID: 13221 RVA: 0x000A7B54 File Offset: 0x000A5D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CompareVersion(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_CompareVersion_Internal_Static_Boolean_PlayableOutputHandle_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033A6 RID: 13222 RVA: 0x000A7BBC File Offset: 0x000A5DBC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 846140, RefRangeEnd = 846147, XrefRangeStart = 846135, XrefRangeEnd = 846140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_IsValid_Internal_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033A7 RID: 13223 RVA: 0x000A7C00 File Offset: 0x000A5E00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846152, RefRangeEnd = 846154, XrefRangeStart = 846147, XrefRangeEnd = 846152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetPlayableOutputType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_GetPlayableOutputType_Internal_Type_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x000A7C48 File Offset: 0x000A5E48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846159, RefRangeEnd = 846160, XrefRangeStart = 846154, XrefRangeEnd = 846159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetReferenceObject(Object target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetReferenceObject_Internal_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x000A7C94 File Offset: 0x000A5E94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846165, RefRangeEnd = 846166, XrefRangeStart = 846160, XrefRangeEnd = 846165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUserData(Object target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetUserData_Internal_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x000A7CE0 File Offset: 0x000A5EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846171, RefRangeEnd = 846172, XrefRangeStart = 846166, XrefRangeEnd = 846171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetSourcePlayable()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_GetSourcePlayable_Internal_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x000A7D24 File Offset: 0x000A5F24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846177, RefRangeEnd = 846178, XrefRangeStart = 846172, XrefRangeEnd = 846177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSourcePlayable(PlayableHandle target, int port)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetSourcePlayable_Internal_Void_PlayableHandle_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x000A7D7C File Offset: 0x000A5F7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846183, RefRangeEnd = 846184, XrefRangeStart = 846178, XrefRangeEnd = 846183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSourceOutputPort()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_GetSourceOutputPort_Internal_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x000A7DC0 File Offset: 0x000A5FC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846191, RefRangeEnd = 846192, XrefRangeStart = 846184, XrefRangeEnd = 846191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetWeight(float weight)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref weight;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetWeight_Internal_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x000A7E08 File Offset: 0x000A6008
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846197, RefRangeEnd = 846198, XrefRangeStart = 846192, XrefRangeEnd = 846197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushNotification(PlayableHandle origin, INotification notification, Object context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(notification);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_PushNotification_Internal_Void_PlayableHandle_INotification_Object_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x000A7E80 File Offset: 0x000A6080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846203, RefRangeEnd = 846204, XrefRangeStart = 846198, XrefRangeEnd = 846203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNotificationReceiver(INotificationReceiver receiver)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(receiver);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_AddNotificationReceiver_Internal_Void_INotificationReceiver_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x000A7ECC File Offset: 0x000A60CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846204, XrefRangeEnd = 846206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid_Injected(ref PlayableOutputHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x000A7F20 File Offset: 0x000A6120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846206, XrefRangeEnd = 846208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetPlayableOutputType_Injected(ref PlayableOutputHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_GetPlayableOutputType_Injected_Private_Static_Type_byref_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x000A7F7C File Offset: 0x000A617C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846208, XrefRangeEnd = 846210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetReferenceObject_Injected(ref PlayableOutputHandle _unity_self, Object target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetReferenceObject_Injected_Private_Static_Void_byref_PlayableOutputHandle_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x000A7FDC File Offset: 0x000A61DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846210, XrefRangeEnd = 846212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetUserData_Injected(ref PlayableOutputHandle _unity_self, Object target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetUserData_Injected_Private_Static_Void_byref_PlayableOutputHandle_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x000A803C File Offset: 0x000A623C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846212, XrefRangeEnd = 846214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, out PlayableHandle ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_GetSourcePlayable_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x000A8098 File Offset: 0x000A6298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846214, XrefRangeEnd = 846216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle target, int port)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &target;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetSourcePlayable_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x000A8108 File Offset: 0x000A6308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846216, XrefRangeEnd = 846218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSourceOutputPort_Injected(ref PlayableOutputHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_GetSourceOutputPort_Injected_Private_Static_Int32_byref_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x000A815C File Offset: 0x000A635C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846218, XrefRangeEnd = 846220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetWeight_Injected(ref PlayableOutputHandle _unity_self, float weight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_SetWeight_Injected_Private_Static_Void_byref_PlayableOutputHandle_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x000A81B8 File Offset: 0x000A63B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846220, XrefRangeEnd = 846222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushNotification_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle origin, INotification notification, Object context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(notification);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_PushNotification_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_INotification_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x000A8244 File Offset: 0x000A6444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846222, XrefRangeEnd = 846224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddNotificationReceiver_Injected(ref PlayableOutputHandle _unity_self, INotificationReceiver receiver)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(receiver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableOutputHandle.NativeMethodInfoPtr_AddNotificationReceiver_Injected_Private_Static_Void_byref_PlayableOutputHandle_INotificationReceiver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x000A82A4 File Offset: 0x000A64A4
		// Note: this type is marked as 'beforefieldinit'.
		static PlayableOutputHandle()
		{
			Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "PlayableOutputHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr);
			PlayableOutputHandle.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, "m_Handle");
			PlayableOutputHandle.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, "m_Version");
			PlayableOutputHandle.NativeFieldInfoPtr_m_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, "m_Null");
			PlayableOutputHandle.NativeMethodInfoPtr_get_Null_Public_Static_get_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667132);
			PlayableOutputHandle.NativeMethodInfoPtr_IsPlayableOutputOfType_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667133);
			PlayableOutputHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667134);
			PlayableOutputHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_PlayableOutputHandle_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667135);
			PlayableOutputHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667136);
			PlayableOutputHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667137);
			PlayableOutputHandle.NativeMethodInfoPtr_CompareVersion_Internal_Static_Boolean_PlayableOutputHandle_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667138);
			PlayableOutputHandle.NativeMethodInfoPtr_IsValid_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667139);
			PlayableOutputHandle.NativeMethodInfoPtr_GetPlayableOutputType_Internal_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667140);
			PlayableOutputHandle.NativeMethodInfoPtr_SetReferenceObject_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667141);
			PlayableOutputHandle.NativeMethodInfoPtr_SetUserData_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667142);
			PlayableOutputHandle.NativeMethodInfoPtr_GetSourcePlayable_Internal_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667143);
			PlayableOutputHandle.NativeMethodInfoPtr_SetSourcePlayable_Internal_Void_PlayableHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667144);
			PlayableOutputHandle.NativeMethodInfoPtr_GetSourceOutputPort_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667145);
			PlayableOutputHandle.NativeMethodInfoPtr_SetWeight_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667146);
			PlayableOutputHandle.NativeMethodInfoPtr_PushNotification_Internal_Void_PlayableHandle_INotification_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667147);
			PlayableOutputHandle.NativeMethodInfoPtr_AddNotificationReceiver_Internal_Void_INotificationReceiver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667148);
			PlayableOutputHandle.NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667150);
			PlayableOutputHandle.NativeMethodInfoPtr_GetPlayableOutputType_Injected_Private_Static_Type_byref_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667151);
			PlayableOutputHandle.NativeMethodInfoPtr_SetReferenceObject_Injected_Private_Static_Void_byref_PlayableOutputHandle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667152);
			PlayableOutputHandle.NativeMethodInfoPtr_SetUserData_Injected_Private_Static_Void_byref_PlayableOutputHandle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667153);
			PlayableOutputHandle.NativeMethodInfoPtr_GetSourcePlayable_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667154);
			PlayableOutputHandle.NativeMethodInfoPtr_SetSourcePlayable_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667155);
			PlayableOutputHandle.NativeMethodInfoPtr_GetSourceOutputPort_Injected_Private_Static_Int32_byref_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667156);
			PlayableOutputHandle.NativeMethodInfoPtr_SetWeight_Injected_Private_Static_Void_byref_PlayableOutputHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667157);
			PlayableOutputHandle.NativeMethodInfoPtr_PushNotification_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_INotification_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667158);
			PlayableOutputHandle.NativeMethodInfoPtr_AddNotificationReceiver_Injected_Private_Static_Void_byref_PlayableOutputHandle_INotificationReceiver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, 100667159);
			PlayableOutputHandle.IsNull_InjectedDelegateField = IL2CPP.ResolveICall<PlayableOutputHandle.IsNull_InjectedDelegate>("UnityEngine.Playables.PlayableOutputHandle::IsNull_Injected");
			PlayableOutputHandle.GetReferenceObject_InjectedDelegateField = IL2CPP.ResolveICall<PlayableOutputHandle.GetReferenceObject_InjectedDelegate>("UnityEngine.Playables.PlayableOutputHandle::GetReferenceObject_Injected");
			PlayableOutputHandle.GetUserData_InjectedDelegateField = IL2CPP.ResolveICall<PlayableOutputHandle.GetUserData_InjectedDelegate>("UnityEngine.Playables.PlayableOutputHandle::GetUserData_Injected");
			PlayableOutputHandle.GetWeight_InjectedDelegateField = IL2CPP.ResolveICall<PlayableOutputHandle.GetWeight_InjectedDelegate>("UnityEngine.Playables.PlayableOutputHandle::GetWeight_Injected");
			PlayableOutputHandle.GetNotificationReceivers_InjectedDelegateField = IL2CPP.ResolveICall<PlayableOutputHandle.GetNotificationReceivers_InjectedDelegate>("UnityEngine.Playables.PlayableOutputHandle::GetNotificationReceivers_Injected");
			PlayableOutputHandle.RemoveNotificationReceiver_InjectedDelegateField = IL2CPP.ResolveICall<PlayableOutputHandle.RemoveNotificationReceiver_InjectedDelegate>("UnityEngine.Playables.PlayableOutputHandle::RemoveNotificationReceiver_Injected");
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x000A8586 File Offset: 0x000A6786
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060033BC RID: 13244 RVA: 0x000A8598 File Offset: 0x000A6798
		// (set) Token: 0x060033BD RID: 13245 RVA: 0x000A85B6 File Offset: 0x000A67B6
		public unsafe static PlayableOutputHandle m_Null
		{
			get
			{
				PlayableOutputHandle playableOutputHandle;
				IL2CPP.il2cpp_field_static_get_value(PlayableOutputHandle.NativeFieldInfoPtr_m_Null, (void*)(&playableOutputHandle));
				return playableOutputHandle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayableOutputHandle.NativeFieldInfoPtr_m_Null, (void*)(&value));
			}
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x000A85C8 File Offset: 0x000A67C8
		public static bool operator !=(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
		{
			return !PlayableOutputHandle.CompareVersion(lhs, rhs);
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x000A85E4 File Offset: 0x000A67E4
		public bool IsNull()
		{
			return PlayableOutputHandle.IsNull_Injected(ref this);
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x000A85EC File Offset: 0x000A67EC
		public Object GetReferenceObject()
		{
			return PlayableOutputHandle.GetReferenceObject_Injected(ref this);
		}

		// Token: 0x060033C1 RID: 13249 RVA: 0x000A85F4 File Offset: 0x000A67F4
		public Object GetUserData()
		{
			return PlayableOutputHandle.GetUserData_Injected(ref this);
		}

		// Token: 0x060033C2 RID: 13250 RVA: 0x000A85FC File Offset: 0x000A67FC
		public float GetWeight()
		{
			return PlayableOutputHandle.GetWeight_Injected(ref this);
		}

		// Token: 0x060033C3 RID: 13251 RVA: 0x000A8604 File Offset: 0x000A6804
		public Il2CppReferenceArray<INotificationReceiver> GetNotificationReceivers()
		{
			return PlayableOutputHandle.GetNotificationReceivers_Injected(ref this);
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x000A860C File Offset: 0x000A680C
		public void RemoveNotificationReceiver(INotificationReceiver receiver)
		{
			PlayableOutputHandle.RemoveNotificationReceiver_Injected(ref this, receiver);
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x000A8615 File Offset: 0x000A6815
		public static bool IsNull_Injected(ref PlayableOutputHandle _unity_self)
		{
			return PlayableOutputHandle.IsNull_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x000A8628 File Offset: 0x000A6828
		public static Object GetReferenceObject_Injected(ref PlayableOutputHandle _unity_self)
		{
			IntPtr intPtr = PlayableOutputHandle.GetReferenceObject_InjectedDelegateField(ref _unity_self);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x000A865C File Offset: 0x000A685C
		public static Object GetUserData_Injected(ref PlayableOutputHandle _unity_self)
		{
			IntPtr intPtr = PlayableOutputHandle.GetUserData_InjectedDelegateField(ref _unity_self);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x000A868F File Offset: 0x000A688F
		public static float GetWeight_Injected(ref PlayableOutputHandle _unity_self)
		{
			return PlayableOutputHandle.GetWeight_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x000A86A0 File Offset: 0x000A68A0
		public static Il2CppReferenceArray<INotificationReceiver> GetNotificationReceivers_Injected(ref PlayableOutputHandle _unity_self)
		{
			IntPtr intPtr = PlayableOutputHandle.GetNotificationReceivers_InjectedDelegateField(ref _unity_self);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<INotificationReceiver>>(intPtr2) : null;
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x000A86D3 File Offset: 0x000A68D3
		public static void RemoveNotificationReceiver_Injected(ref PlayableOutputHandle _unity_self, INotificationReceiver receiver)
		{
			PlayableOutputHandle.RemoveNotificationReceiver_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(receiver));
		}

		// Token: 0x040020C3 RID: 8387
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040020C4 RID: 8388
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x040020C5 RID: 8389
		private static readonly IntPtr NativeFieldInfoPtr_m_Null;

		// Token: 0x040020C6 RID: 8390
		private static readonly IntPtr NativeMethodInfoPtr_get_Null_Public_Static_get_PlayableOutputHandle_0;

		// Token: 0x040020C7 RID: 8391
		private static readonly IntPtr NativeMethodInfoPtr_IsPlayableOutputOfType_Internal_Boolean_0;

		// Token: 0x040020C8 RID: 8392
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040020C9 RID: 8393
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_PlayableOutputHandle_PlayableOutputHandle_0;

		// Token: 0x040020CA RID: 8394
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040020CB RID: 8395
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PlayableOutputHandle_0;

		// Token: 0x040020CC RID: 8396
		private static readonly IntPtr NativeMethodInfoPtr_CompareVersion_Internal_Static_Boolean_PlayableOutputHandle_PlayableOutputHandle_0;

		// Token: 0x040020CD RID: 8397
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Internal_Boolean_0;

		// Token: 0x040020CE RID: 8398
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayableOutputType_Internal_Type_0;

		// Token: 0x040020CF RID: 8399
		private static readonly IntPtr NativeMethodInfoPtr_SetReferenceObject_Internal_Void_Object_0;

		// Token: 0x040020D0 RID: 8400
		private static readonly IntPtr NativeMethodInfoPtr_SetUserData_Internal_Void_Object_0;

		// Token: 0x040020D1 RID: 8401
		private static readonly IntPtr NativeMethodInfoPtr_GetSourcePlayable_Internal_PlayableHandle_0;

		// Token: 0x040020D2 RID: 8402
		private static readonly IntPtr NativeMethodInfoPtr_SetSourcePlayable_Internal_Void_PlayableHandle_Int32_0;

		// Token: 0x040020D3 RID: 8403
		private static readonly IntPtr NativeMethodInfoPtr_GetSourceOutputPort_Internal_Int32_0;

		// Token: 0x040020D4 RID: 8404
		private static readonly IntPtr NativeMethodInfoPtr_SetWeight_Internal_Void_Single_0;

		// Token: 0x040020D5 RID: 8405
		private static readonly IntPtr NativeMethodInfoPtr_PushNotification_Internal_Void_PlayableHandle_INotification_Object_0;

		// Token: 0x040020D6 RID: 8406
		private static readonly IntPtr NativeMethodInfoPtr_AddNotificationReceiver_Internal_Void_INotificationReceiver_0;

		// Token: 0x040020D7 RID: 8407
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableOutputHandle_0;

		// Token: 0x040020D8 RID: 8408
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayableOutputType_Injected_Private_Static_Type_byref_PlayableOutputHandle_0;

		// Token: 0x040020D9 RID: 8409
		private static readonly IntPtr NativeMethodInfoPtr_SetReferenceObject_Injected_Private_Static_Void_byref_PlayableOutputHandle_Object_0;

		// Token: 0x040020DA RID: 8410
		private static readonly IntPtr NativeMethodInfoPtr_SetUserData_Injected_Private_Static_Void_byref_PlayableOutputHandle_Object_0;

		// Token: 0x040020DB RID: 8411
		private static readonly IntPtr NativeMethodInfoPtr_GetSourcePlayable_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_0;

		// Token: 0x040020DC RID: 8412
		private static readonly IntPtr NativeMethodInfoPtr_SetSourcePlayable_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_Int32_0;

		// Token: 0x040020DD RID: 8413
		private static readonly IntPtr NativeMethodInfoPtr_GetSourceOutputPort_Injected_Private_Static_Int32_byref_PlayableOutputHandle_0;

		// Token: 0x040020DE RID: 8414
		private static readonly IntPtr NativeMethodInfoPtr_SetWeight_Injected_Private_Static_Void_byref_PlayableOutputHandle_Single_0;

		// Token: 0x040020DF RID: 8415
		private static readonly IntPtr NativeMethodInfoPtr_PushNotification_Injected_Private_Static_Void_byref_PlayableOutputHandle_byref_PlayableHandle_INotification_Object_0;

		// Token: 0x040020E0 RID: 8416
		private static readonly IntPtr NativeMethodInfoPtr_AddNotificationReceiver_Injected_Private_Static_Void_byref_PlayableOutputHandle_INotificationReceiver_0;

		// Token: 0x040020E1 RID: 8417
		[FieldOffset(0)]
		public IntPtr m_Handle;

		// Token: 0x040020E2 RID: 8418
		[FieldOffset(8)]
		public uint m_Version;

		// Token: 0x040020E3 RID: 8419
		private static readonly PlayableOutputHandle.IsNull_InjectedDelegate IsNull_InjectedDelegateField;

		// Token: 0x040020E4 RID: 8420
		private static readonly PlayableOutputHandle.GetReferenceObject_InjectedDelegate GetReferenceObject_InjectedDelegateField;

		// Token: 0x040020E5 RID: 8421
		private static readonly PlayableOutputHandle.GetUserData_InjectedDelegate GetUserData_InjectedDelegateField;

		// Token: 0x040020E6 RID: 8422
		private static readonly PlayableOutputHandle.GetWeight_InjectedDelegate GetWeight_InjectedDelegateField;

		// Token: 0x040020E7 RID: 8423
		private static readonly PlayableOutputHandle.GetNotificationReceivers_InjectedDelegate GetNotificationReceivers_InjectedDelegateField;

		// Token: 0x040020E8 RID: 8424
		private static readonly PlayableOutputHandle.RemoveNotificationReceiver_InjectedDelegate RemoveNotificationReceiver_InjectedDelegateField;

		// Token: 0x02000982 RID: 2434
		private sealed class MethodInfoStoreGeneric_IsPlayableOutputOfType_Internal_Boolean_0<T>
		{
			// Token: 0x040020E9 RID: 8425
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableOutputHandle.NativeMethodInfoPtr_IsPlayableOutputOfType_Internal_Boolean_0, Il2CppClassPointerStore<PlayableOutputHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000983 RID: 2435
		// (Invoke) Token: 0x060033CD RID: 13261
		private delegate bool IsNull_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000984 RID: 2436
		// (Invoke) Token: 0x060033CF RID: 13263
		private delegate IntPtr GetReferenceObject_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000985 RID: 2437
		// (Invoke) Token: 0x060033D1 RID: 13265
		private delegate IntPtr GetUserData_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000986 RID: 2438
		// (Invoke) Token: 0x060033D3 RID: 13267
		private delegate float GetWeight_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000987 RID: 2439
		// (Invoke) Token: 0x060033D5 RID: 13269
		private delegate IntPtr GetNotificationReceivers_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000988 RID: 2440
		// (Invoke) Token: 0x060033D7 RID: 13271
		private delegate void RemoveNotificationReceiver_InjectedDelegate(IntPtr _unity_self, IntPtr receiver);
	}
}
