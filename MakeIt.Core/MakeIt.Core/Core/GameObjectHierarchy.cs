using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using MakeIt.Numerics;
using UnityEngine;

namespace MakeIt.Core
{
	// Token: 0x02000004 RID: 4
	public static class GameObjectHierarchy : global::Il2CppSystem.Object
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002534 File Offset: 0x00000734
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1180103, RefRangeEnd = 1180106, XrefRangeStart = 1180089, XrefRangeEnd = 1180103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ForAllRigidbodyColliders(Transform transform, Action<Collider> action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_ForAllRigidbodyColliders_Public_Static_Void_Transform_Action_1_Collider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002598 File Offset: 0x00000798
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1180120, RefRangeEnd = 1180123, XrefRangeStart = 1180106, XrefRangeEnd = 1180120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ForAllRigidbodyColliders(Transform transform, Action<Collider2D> action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_ForAllRigidbodyColliders_Public_Static_Void_Transform_Action_1_Collider2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025FC File Offset: 0x000007FC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1180126, RefRangeEnd = 1180132, XrefRangeStart = 1180123, XrefRangeEnd = 1180126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ForAllComponents<TComponent>(Transform transform, Action<TComponent> action) where TComponent : Component
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.MethodInfoStoreGeneric_ForAllComponents_Public_Static_Void_Transform_Action_1_TComponent_0<TComponent>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002660 File Offset: 0x00000860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180132, XrefRangeEnd = 1180143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GetColliderGroupAxisAlignedBoxBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetColliderGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026B8 File Offset: 0x000008B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180143, XrefRangeEnd = 1180155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sphere GetColliderGroupSphereBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetColliderGroupSphereBounds_Public_Static_Sphere_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002710 File Offset: 0x00000910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180155, XrefRangeEnd = 1180166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GetCollider2DGroupAxisAlignedBoxBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetCollider2DGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002768 File Offset: 0x00000968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180166, XrefRangeEnd = 1180178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sphere GetCollider2DGroupSphereBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetCollider2DGroupSphereBounds_Public_Static_Sphere_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000027C0 File Offset: 0x000009C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180178, XrefRangeEnd = 1180192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GetLightGroupAxisAlignedBoxBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetLightGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002818 File Offset: 0x00000A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180192, XrefRangeEnd = 1180206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sphere GetLightGroupSphereBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetLightGroupSphereBounds_Public_Static_Sphere_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002870 File Offset: 0x00000A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180206, XrefRangeEnd = 1180219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GetMeshGroupAxisAlignedBoxBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetMeshGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000028C8 File Offset: 0x00000AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180219, XrefRangeEnd = 1180232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sphere GetMeshGroupSphereBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetMeshGroupSphereBounds_Public_Static_Sphere_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002920 File Offset: 0x00000B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180232, XrefRangeEnd = 1180245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GetSpriteGroupAxisAlignedBoxBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetSpriteGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002978 File Offset: 0x00000B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180245, XrefRangeEnd = 1180258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sphere GetSpriteGroupSphereBounds(Transform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.NativeMethodInfoPtr_GetSpriteGroupSphereBounds_Public_Static_Sphere_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000029D0 File Offset: 0x00000BD0
		// Note: this type is marked as 'beforefieldinit'.
		static GameObjectHierarchy()
		{
			Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Core.dll", "MakeIt.Core", "GameObjectHierarchy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr);
			GameObjectHierarchy.NativeMethodInfoPtr_ForAllRigidbodyColliders_Public_Static_Void_Transform_Action_1_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663308);
			GameObjectHierarchy.NativeMethodInfoPtr_ForAllRigidbodyColliders_Public_Static_Void_Transform_Action_1_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663309);
			GameObjectHierarchy.NativeMethodInfoPtr_ForAllComponents_Public_Static_Void_Transform_Action_1_TComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663310);
			GameObjectHierarchy.NativeMethodInfoPtr_GetColliderGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663311);
			GameObjectHierarchy.NativeMethodInfoPtr_GetColliderGroupSphereBounds_Public_Static_Sphere_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663312);
			GameObjectHierarchy.NativeMethodInfoPtr_GetCollider2DGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663313);
			GameObjectHierarchy.NativeMethodInfoPtr_GetCollider2DGroupSphereBounds_Public_Static_Sphere_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663314);
			GameObjectHierarchy.NativeMethodInfoPtr_GetLightGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663315);
			GameObjectHierarchy.NativeMethodInfoPtr_GetLightGroupSphereBounds_Public_Static_Sphere_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663316);
			GameObjectHierarchy.NativeMethodInfoPtr_GetMeshGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663317);
			GameObjectHierarchy.NativeMethodInfoPtr_GetMeshGroupSphereBounds_Public_Static_Sphere_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663318);
			GameObjectHierarchy.NativeMethodInfoPtr_GetSpriteGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663319);
			GameObjectHierarchy.NativeMethodInfoPtr_GetSpriteGroupSphereBounds_Public_Static_Sphere_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, 100663320);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000020DC File Offset: 0x000002DC
		public GameObjectHierarchy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_ForAllRigidbodyColliders_Public_Static_Void_Transform_Action_1_Collider_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_ForAllRigidbodyColliders_Public_Static_Void_Transform_Action_1_Collider2D_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_ForAllComponents_Public_Static_Void_Transform_Action_1_TComponent_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_GetColliderGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_GetColliderGroupSphereBounds_Public_Static_Sphere_Transform_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_GetCollider2DGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_GetCollider2DGroupSphereBounds_Public_Static_Sphere_Transform_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_GetLightGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_GetLightGroupSphereBounds_Public_Static_Sphere_Transform_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_GetMeshGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_GetMeshGroupSphereBounds_Public_Static_Sphere_Transform_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteGroupAxisAlignedBoxBounds_Public_Static_Bounds_Transform_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteGroupSphereBounds_Public_Static_Sphere_Transform_0;

		// Token: 0x02000005 RID: 5
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0 : global::Il2CppSystem.Object
		{
			// Token: 0x0600001F RID: 31 RVA: 0x00002B04 File Offset: 0x00000D04
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000020 RID: 32 RVA: 0x00002B50 File Offset: 0x00000D50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180004, XrefRangeEnd = 1180006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetColliderGroupAxisAlignedBoxBounds_b__0(Collider collider)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeMethodInfoPtr__GetColliderGroupAxisAlignedBoxBounds_b__0_Internal_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000021 RID: 33 RVA: 0x00002BAC File Offset: 0x00000DAC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0>.NativeClassPtr, 100663321);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeMethodInfoPtr__GetColliderGroupAxisAlignedBoxBounds_b__0_Internal_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0>.NativeClassPtr, 100663322);
			}

			// Token: 0x06000022 RID: 34 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000023 RID: 35 RVA: 0x00002C28 File Offset: 0x00000E28
			// (set) Token: 0x06000024 RID: 36 RVA: 0x00002C50 File Offset: 0x00000E50
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000025 RID: 37 RVA: 0x00002C74 File Offset: 0x00000E74
			// (set) Token: 0x06000026 RID: 38 RVA: 0x00002C9C File Offset: 0x00000E9C
			public unsafe Bounds bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo0.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x0400001D RID: 29
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x0400001E RID: 30
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x0400001F RID: 31
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000020 RID: 32
			private static readonly IntPtr NativeMethodInfoPtr__GetColliderGroupAxisAlignedBoxBounds_b__0_Internal_Void_Collider_0;
		}

		// Token: 0x02000006 RID: 6
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0 : global::Il2CppSystem.Object
		{
			// Token: 0x06000027 RID: 39 RVA: 0x00002CC0 File Offset: 0x00000EC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002D0C File Offset: 0x00000F0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180006, XrefRangeEnd = 1180022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetColliderGroupSphereBounds_b__0(Collider collider)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeMethodInfoPtr__GetColliderGroupSphereBounds_b__0_Internal_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00002D68 File Offset: 0x00000F68
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr, "transform");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr, 100663323);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeMethodInfoPtr__GetColliderGroupSphereBounds_b__0_Internal_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0>.NativeClassPtr, 100663324);
			}

			// Token: 0x0600002A RID: 42 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600002B RID: 43 RVA: 0x00002DF8 File Offset: 0x00000FF8
			// (set) Token: 0x0600002C RID: 44 RVA: 0x00002E2C File Offset: 0x0000102C
			public unsafe Transform transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x0600002D RID: 45 RVA: 0x00002E54 File Offset: 0x00001054
			// (set) Token: 0x0600002E RID: 46 RVA: 0x00002E7C File Offset: 0x0000107C
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x0600002F RID: 47 RVA: 0x00002EA0 File Offset: 0x000010A0
			// (set) Token: 0x06000030 RID: 48 RVA: 0x00002EC8 File Offset: 0x000010C8
			public unsafe Sphere bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo0.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x04000021 RID: 33
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x04000022 RID: 34
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x04000023 RID: 35
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x04000024 RID: 36
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000025 RID: 37
			private static readonly IntPtr NativeMethodInfoPtr__GetColliderGroupSphereBounds_b__0_Internal_Void_Collider_0;
		}

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1 : global::Il2CppSystem.Object
		{
			// Token: 0x06000031 RID: 49 RVA: 0x00002EEC File Offset: 0x000010EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000032 RID: 50 RVA: 0x00002F38 File Offset: 0x00001138
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180022, XrefRangeEnd = 1180024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetCollider2DGroupAxisAlignedBoxBounds_b__0(Collider2D collider)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeMethodInfoPtr__GetCollider2DGroupAxisAlignedBoxBounds_b__0_Internal_Void_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000033 RID: 51 RVA: 0x00002F94 File Offset: 0x00001194
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1>.NativeClassPtr, 100663325);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeMethodInfoPtr__GetCollider2DGroupAxisAlignedBoxBounds_b__0_Internal_Void_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1>.NativeClassPtr, 100663326);
			}

			// Token: 0x06000034 RID: 52 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000035 RID: 53 RVA: 0x00003010 File Offset: 0x00001210
			// (set) Token: 0x06000036 RID: 54 RVA: 0x00003038 File Offset: 0x00001238
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000037 RID: 55 RVA: 0x0000305C File Offset: 0x0000125C
			// (set) Token: 0x06000038 RID: 56 RVA: 0x00003084 File Offset: 0x00001284
			public unsafe Bounds bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVocoVoCo1.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x04000026 RID: 38
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000029 RID: 41
			private static readonly IntPtr NativeMethodInfoPtr__GetCollider2DGroupAxisAlignedBoxBounds_b__0_Internal_Void_Collider2D_0;
		}

		// Token: 0x02000008 RID: 8
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1 : global::Il2CppSystem.Object
		{
			// Token: 0x06000039 RID: 57 RVA: 0x000030A8 File Offset: 0x000012A8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600003A RID: 58 RVA: 0x000030F4 File Offset: 0x000012F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180024, XrefRangeEnd = 1180038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetCollider2DGroupSphereBounds_b__0(Collider2D collider)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeMethodInfoPtr__GetCollider2DGroupSphereBounds_b__0_Internal_Void_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600003B RID: 59 RVA: 0x00003150 File Offset: 0x00001350
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr, "transform");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr, 100663327);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeMethodInfoPtr__GetCollider2DGroupSphereBounds_b__0_Internal_Void_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1>.NativeClassPtr, 100663328);
			}

			// Token: 0x0600003C RID: 60 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x0600003D RID: 61 RVA: 0x000031E0 File Offset: 0x000013E0
			// (set) Token: 0x0600003E RID: 62 RVA: 0x00003214 File Offset: 0x00001414
			public unsafe Transform transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600003F RID: 63 RVA: 0x0000323C File Offset: 0x0000143C
			// (set) Token: 0x06000040 RID: 64 RVA: 0x00003264 File Offset: 0x00001464
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000041 RID: 65 RVA: 0x00003288 File Offset: 0x00001488
			// (set) Token: 0x06000042 RID: 66 RVA: 0x000032B0 File Offset: 0x000014B0
			public unsafe Sphere bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVocoVoCo1.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeMethodInfoPtr__GetCollider2DGroupSphereBounds_b__0_Internal_Void_Collider2D_0;
		}

		// Token: 0x02000009 RID: 9
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000043 RID: 67 RVA: 0x000032D4 File Offset: 0x000014D4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000044 RID: 68 RVA: 0x00003320 File Offset: 0x00001520
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180038, XrefRangeEnd = 1180067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetLightGroupAxisAlignedBoxBounds_b__0(Light light)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeMethodInfoPtr__GetLightGroupAxisAlignedBoxBounds_b__0_Internal_Void_Light_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000045 RID: 69 RVA: 0x0000337C File Offset: 0x0000157C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr, "transform");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr, 100663329);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeMethodInfoPtr__GetLightGroupAxisAlignedBoxBounds_b__0_Internal_Void_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique>.NativeClassPtr, 100663330);
			}

			// Token: 0x06000046 RID: 70 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000047 RID: 71 RVA: 0x0000340C File Offset: 0x0000160C
			// (set) Token: 0x06000048 RID: 72 RVA: 0x00003440 File Offset: 0x00001640
			public unsafe Transform transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000049 RID: 73 RVA: 0x00003468 File Offset: 0x00001668
			// (set) Token: 0x0600004A RID: 74 RVA: 0x00003490 File Offset: 0x00001690
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600004B RID: 75 RVA: 0x000034B4 File Offset: 0x000016B4
			// (set) Token: 0x0600004C RID: 76 RVA: 0x000034DC File Offset: 0x000016DC
			public unsafe Bounds bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinboBoUnique.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x04000031 RID: 49
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x04000032 RID: 50
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeMethodInfoPtr__GetLightGroupAxisAlignedBoxBounds_b__0_Internal_Void_Light_0;
		}

		// Token: 0x0200000A RID: 10
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600004D RID: 77 RVA: 0x00003500 File Offset: 0x00001700
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600004E RID: 78 RVA: 0x0000354C File Offset: 0x0000174C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180067, XrefRangeEnd = 1180085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetLightGroupSphereBounds_b__0(Light light)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeMethodInfoPtr__GetLightGroupSphereBounds_b__0_Internal_Void_Light_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600004F RID: 79 RVA: 0x000035A8 File Offset: 0x000017A8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr, "transform");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr, 100663331);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeMethodInfoPtr__GetLightGroupSphereBounds_b__0_Internal_Void_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique>.NativeClassPtr, 100663332);
			}

			// Token: 0x06000050 RID: 80 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000051 RID: 81 RVA: 0x00003638 File Offset: 0x00001838
			// (set) Token: 0x06000052 RID: 82 RVA: 0x0000366C File Offset: 0x0000186C
			public unsafe Transform transform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_transform);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000053 RID: 83 RVA: 0x00003694 File Offset: 0x00001894
			// (set) Token: 0x06000054 RID: 84 RVA: 0x000036BC File Offset: 0x000018BC
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000055 RID: 85 RVA: 0x000036E0 File Offset: 0x000018E0
			// (set) Token: 0x06000056 RID: 86 RVA: 0x00003708 File Offset: 0x00001908
			public unsafe Sphere bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedTrtrBoinSpboVoliVoLiUnique.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x04000034 RID: 52
			private static readonly IntPtr NativeFieldInfoPtr_transform;

			// Token: 0x04000035 RID: 53
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x04000037 RID: 55
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000038 RID: 56
			private static readonly IntPtr NativeMethodInfoPtr__GetLightGroupSphereBounds_b__0_Internal_Void_Light_0;
		}

		// Token: 0x0200000B RID: 11
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000057 RID: 87 RVA: 0x0000372C File Offset: 0x0000192C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00003778 File Offset: 0x00001978
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180085, XrefRangeEnd = 1180087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetMeshGroupAxisAlignedBoxBounds_b__0(MeshRenderer meshRenderer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(meshRenderer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeMethodInfoPtr__GetMeshGroupAxisAlignedBoxBounds_b__0_Internal_Void_MeshRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000059 RID: 89 RVA: 0x000037D4 File Offset: 0x000019D4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique>.NativeClassPtr, 100663333);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeMethodInfoPtr__GetMeshGroupAxisAlignedBoxBounds_b__0_Internal_Void_MeshRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique>.NativeClassPtr, 100663334);
			}

			// Token: 0x0600005A RID: 90 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x0600005B RID: 91 RVA: 0x00003850 File Offset: 0x00001A50
			// (set) Token: 0x0600005C RID: 92 RVA: 0x00003878 File Offset: 0x00001A78
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600005D RID: 93 RVA: 0x0000389C File Offset: 0x00001A9C
			// (set) Token: 0x0600005E RID: 94 RVA: 0x000038C4 File Offset: 0x00001AC4
			public unsafe Bounds bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVomeVoMeUnique.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x04000039 RID: 57
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x0400003A RID: 58
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x0400003B RID: 59
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeMethodInfoPtr__GetMeshGroupAxisAlignedBoxBounds_b__0_Internal_Void_MeshRenderer_0;
		}

		// Token: 0x0200000C RID: 12
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600005F RID: 95 RVA: 0x000038E8 File Offset: 0x00001AE8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00003934 File Offset: 0x00001B34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180087, XrefRangeEnd = 1180089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetMeshGroupSphereBounds_b__0(MeshRenderer meshRenderer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(meshRenderer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeMethodInfoPtr__GetMeshGroupSphereBounds_b__0_Internal_Void_MeshRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000061 RID: 97 RVA: 0x00003990 File Offset: 0x00001B90
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique>.NativeClassPtr, 100663335);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeMethodInfoPtr__GetMeshGroupSphereBounds_b__0_Internal_Void_MeshRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique>.NativeClassPtr, 100663336);
			}

			// Token: 0x06000062 RID: 98 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x06000063 RID: 99 RVA: 0x00003A0C File Offset: 0x00001C0C
			// (set) Token: 0x06000064 RID: 100 RVA: 0x00003A34 File Offset: 0x00001C34
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000065 RID: 101 RVA: 0x00003A58 File Offset: 0x00001C58
			// (set) Token: 0x06000066 RID: 102 RVA: 0x00003A80 File Offset: 0x00001C80
			public unsafe Sphere bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVomeVoMeUnique.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeMethodInfoPtr__GetMeshGroupSphereBounds_b__0_Internal_Void_MeshRenderer_0;
		}

		// Token: 0x0200000D RID: 13
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000067 RID: 103 RVA: 0x00003AA4 File Offset: 0x00001CA4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000068 RID: 104 RVA: 0x00003AF0 File Offset: 0x00001CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetSpriteGroupAxisAlignedBoxBounds_b__0(SpriteRenderer spriteRenderer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteRenderer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeMethodInfoPtr__GetSpriteGroupAxisAlignedBoxBounds_b__0_Internal_Void_SpriteRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000069 RID: 105 RVA: 0x00003B4C File Offset: 0x00001D4C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique>.NativeClassPtr, 100663337);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeMethodInfoPtr__GetSpriteGroupAxisAlignedBoxBounds_b__0_Internal_Void_SpriteRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique>.NativeClassPtr, 100663338);
			}

			// Token: 0x0600006A RID: 106 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600006B RID: 107 RVA: 0x00003BC8 File Offset: 0x00001DC8
			// (set) Token: 0x0600006C RID: 108 RVA: 0x00003BF0 File Offset: 0x00001DF0
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x0600006D RID: 109 RVA: 0x00003C14 File Offset: 0x00001E14
			// (set) Token: 0x0600006E RID: 110 RVA: 0x00003C3C File Offset: 0x00001E3C
			public unsafe Bounds bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinboBoVospVoSpUnique.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeMethodInfoPtr__GetSpriteGroupAxisAlignedBoxBounds_b__0_Internal_Void_SpriteRenderer_0;
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("MakeIt.Core.GameObjectHierarchy/<>c__DisplayClass12_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600006F RID: 111 RVA: 0x00003C60 File Offset: 0x00001E60
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00003CAC File Offset: 0x00001EAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetSpriteGroupSphereBounds_b__0(SpriteRenderer spriteRenderer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteRenderer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeMethodInfoPtr__GetSpriteGroupSphereBounds_b__0_Internal_Void_SpriteRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000071 RID: 113 RVA: 0x00003D08 File Offset: 0x00001F08
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique()
			{
				Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique>.NativeClassPtr);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique>.NativeClassPtr, "initialized");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique>.NativeClassPtr, "bounds");
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique>.NativeClassPtr, 100663339);
				GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeMethodInfoPtr__GetSpriteGroupSphereBounds_b__0_Internal_Void_SpriteRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique>.NativeClassPtr, 100663340);
			}

			// Token: 0x06000072 RID: 114 RVA: 0x000020DC File Offset: 0x000002DC
			public ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000073 RID: 115 RVA: 0x00003D84 File Offset: 0x00001F84
			// (set) Token: 0x06000074 RID: 116 RVA: 0x00003DAC File Offset: 0x00001FAC
			public unsafe bool initialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeFieldInfoPtr_initialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeFieldInfoPtr_initialized)) = value;
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000075 RID: 117 RVA: 0x00003DD0 File Offset: 0x00001FD0
			// (set) Token: 0x06000076 RID: 118 RVA: 0x00003DF8 File Offset: 0x00001FF8
			public unsafe Sphere bounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeFieldInfoPtr_bounds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameObjectHierarchy.ObjectCompilerGeneratedNPrivateSealedBoinSpboVospVoSpUnique.NativeFieldInfoPtr_bounds)) = value;
				}
			}

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeFieldInfoPtr_initialized;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeFieldInfoPtr_bounds;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeMethodInfoPtr__GetSpriteGroupSphereBounds_b__0_Internal_Void_SpriteRenderer_0;
		}

		// Token: 0x0200000F RID: 15
		private sealed class MethodInfoStoreGeneric_ForAllComponents_Public_Static_Void_Transform_Action_1_TComponent_0<TComponent>
		{
			// Token: 0x04000049 RID: 73
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GameObjectHierarchy.NativeMethodInfoPtr_ForAllComponents_Public_Static_Void_Transform_Action_1_TComponent_0, Il2CppClassPointerStore<GameObjectHierarchy>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TComponent>.NativeClassPtr)) }))));
		}
	}
}
