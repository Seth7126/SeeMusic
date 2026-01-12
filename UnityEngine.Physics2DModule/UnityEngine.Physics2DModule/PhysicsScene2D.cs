using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[StructLayout(2)]
	public struct PhysicsScene2D
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177599, XrefRangeEnd = 1177610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000208C File Offset: 0x0000028C
		[CallerCount(217)]
		[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D0 File Offset: 0x000002D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177610, XrefRangeEnd = 1177613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002128 File Offset: 0x00000328
		[CallerCount(0)]
		public unsafe bool Equals(PhysicsScene2D other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PhysicsScene2D_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000217C File Offset: 0x0000037C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177616, RefRangeEnd = 1177617, XrefRangeStart = 1177613, XrefRangeEnd = 1177616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask = -5)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_RaycastHit2D_Vector2_Vector2_Single_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002208 File Offset: 0x00000408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177617, XrefRangeEnd = 1177619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contactFilter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_RaycastHit2D_Vector2_Vector2_Single_ContactFilter2D_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002294 File Offset: 0x00000494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177619, XrefRangeEnd = 1177621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RaycastHit2D Raycast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contactFilter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Raycast_Internal_Private_Static_RaycastHit2D_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002334 File Offset: 0x00000534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177621, XrefRangeEnd = 1177623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contactFilter;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_Int32_Vector2_Vector2_Single_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000023D8 File Offset: 0x000005D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177623, XrefRangeEnd = 1177625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contactFilter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_RaycastArray_Internal_Private_Static_Int32_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002490 File Offset: 0x00000690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177625, XrefRangeEnd = 1177627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contactFilter;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_Int32_Vector2_Vector2_Single_ContactFilter2D_List_1_RaycastHit2D_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002534 File Offset: 0x00000734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177627, XrefRangeEnd = 1177629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contactFilter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_RaycastList_Internal_Private_Static_Int32_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_List_1_RaycastHit2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000025EC File Offset: 0x000007EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177629, XrefRangeEnd = 1177633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRayIntersection(Ray ray, float distance, Il2CppStructArray<RaycastHit2D> results, int layerMask = -5)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_GetRayIntersection_Public_Int32_Ray_Single_Il2CppStructArray_1_RaycastHit2D_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002680 File Offset: 0x00000880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177633, XrefRangeEnd = 1177635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetRayIntersectionArray_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, Il2CppStructArray<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_GetRayIntersectionArray_Internal_Private_Static_Int32_PhysicsScene2D_Vector3_Vector3_Single_Int32_Il2CppStructArray_1_RaycastHit2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002738 File Offset: 0x00000938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177635, XrefRangeEnd = 1177637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Raycast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &contactFilter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_Raycast_Internal_Injected_Private_Static_Void_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_byref_RaycastHit2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000027E4 File Offset: 0x000009E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177637, XrefRangeEnd = 1177639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &contactFilter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_RaycastArray_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000028A0 File Offset: 0x00000AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177639, XrefRangeEnd = 1177641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &contactFilter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_RaycastList_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_List_1_RaycastHit2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000295C File Offset: 0x00000B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177641, XrefRangeEnd = 1177643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetRayIntersectionArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask, Il2CppStructArray<RaycastHit2D> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &origin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene2D.NativeMethodInfoPtr_GetRayIntersectionArray_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector3_byref_Vector3_Single_Int32_Il2CppStructArray_1_RaycastHit2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002A18 File Offset: 0x00000C18
		// Note: this type is marked as 'beforefieldinit'.
		static PhysicsScene2D()
		{
			Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Physics2DModule.dll", "UnityEngine", "PhysicsScene2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr);
			PhysicsScene2D.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, "m_Handle");
			PhysicsScene2D.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663297);
			PhysicsScene2D.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663298);
			PhysicsScene2D.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663299);
			PhysicsScene2D.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PhysicsScene2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663300);
			PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_RaycastHit2D_Vector2_Vector2_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663301);
			PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_RaycastHit2D_Vector2_Vector2_Single_ContactFilter2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663302);
			PhysicsScene2D.NativeMethodInfoPtr_Raycast_Internal_Private_Static_RaycastHit2D_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663303);
			PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_Int32_Vector2_Vector2_Single_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663304);
			PhysicsScene2D.NativeMethodInfoPtr_RaycastArray_Internal_Private_Static_Int32_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663305);
			PhysicsScene2D.NativeMethodInfoPtr_Raycast_Public_Int32_Vector2_Vector2_Single_ContactFilter2D_List_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663306);
			PhysicsScene2D.NativeMethodInfoPtr_RaycastList_Internal_Private_Static_Int32_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_List_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663307);
			PhysicsScene2D.NativeMethodInfoPtr_GetRayIntersection_Public_Int32_Ray_Single_Il2CppStructArray_1_RaycastHit2D_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663308);
			PhysicsScene2D.NativeMethodInfoPtr_GetRayIntersectionArray_Internal_Private_Static_Int32_PhysicsScene2D_Vector3_Vector3_Single_Int32_Il2CppStructArray_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663309);
			PhysicsScene2D.NativeMethodInfoPtr_Raycast_Internal_Injected_Private_Static_Void_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_byref_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663310);
			PhysicsScene2D.NativeMethodInfoPtr_RaycastArray_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663311);
			PhysicsScene2D.NativeMethodInfoPtr_RaycastList_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_List_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663312);
			PhysicsScene2D.NativeMethodInfoPtr_GetRayIntersectionArray_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector3_byref_Vector3_Single_Int32_Il2CppStructArray_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, 100663313);
			PhysicsScene2D.IsValid_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.IsValid_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::IsValid_Internal_Injected");
			PhysicsScene2D.IsEmpty_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.IsEmpty_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::IsEmpty_Internal_Injected");
			PhysicsScene2D.Linecast_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.Linecast_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::Linecast_Internal_Injected");
			PhysicsScene2D.LinecastArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.LinecastArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::LinecastArray_Internal_Injected");
			PhysicsScene2D.LinecastNonAllocList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.LinecastNonAllocList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::LinecastNonAllocList_Internal_Injected");
			PhysicsScene2D.CircleCast_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.CircleCast_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::CircleCast_Internal_Injected");
			PhysicsScene2D.CircleCastArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.CircleCastArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::CircleCastArray_Internal_Injected");
			PhysicsScene2D.CircleCastList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.CircleCastList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::CircleCastList_Internal_Injected");
			PhysicsScene2D.BoxCast_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.BoxCast_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::BoxCast_Internal_Injected");
			PhysicsScene2D.BoxCastArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.BoxCastArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::BoxCastArray_Internal_Injected");
			PhysicsScene2D.BoxCastList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.BoxCastList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::BoxCastList_Internal_Injected");
			PhysicsScene2D.CapsuleCast_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.CapsuleCast_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::CapsuleCast_Internal_Injected");
			PhysicsScene2D.CapsuleCastArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.CapsuleCastArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::CapsuleCastArray_Internal_Injected");
			PhysicsScene2D.CapsuleCastList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.CapsuleCastList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::CapsuleCastList_Internal_Injected");
			PhysicsScene2D.GetRayIntersection_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.GetRayIntersection_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::GetRayIntersection_Internal_Injected");
			PhysicsScene2D.GetRayIntersectionList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.GetRayIntersectionList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::GetRayIntersectionList_Internal_Injected");
			PhysicsScene2D.OverlapPoint_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapPoint_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapPoint_Internal_Injected");
			PhysicsScene2D.OverlapPointArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapPointArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapPointArray_Internal_Injected");
			PhysicsScene2D.OverlapPointList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapPointList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapPointList_Internal_Injected");
			PhysicsScene2D.OverlapCircle_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapCircle_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapCircle_Internal_Injected");
			PhysicsScene2D.OverlapCircleArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapCircleArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapCircleArray_Internal_Injected");
			PhysicsScene2D.OverlapCircleList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapCircleList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapCircleList_Internal_Injected");
			PhysicsScene2D.OverlapBox_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapBox_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapBox_Internal_Injected");
			PhysicsScene2D.OverlapBoxArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapBoxArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapBoxArray_Internal_Injected");
			PhysicsScene2D.OverlapBoxList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapBoxList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapBoxList_Internal_Injected");
			PhysicsScene2D.OverlapCapsule_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapCapsule_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapCapsule_Internal_Injected");
			PhysicsScene2D.OverlapCapsuleArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapCapsuleArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapCapsuleArray_Internal_Injected");
			PhysicsScene2D.OverlapCapsuleList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapCapsuleList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapCapsuleList_Internal_Injected");
			PhysicsScene2D.OverlapColliderArray_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapColliderArray_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapColliderArray_Internal_Injected");
			PhysicsScene2D.OverlapColliderList_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene2D.OverlapColliderList_Internal_InjectedDelegate>("UnityEngine.PhysicsScene2D::OverlapColliderList_Internal_Injected");
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002D72 File Offset: 0x00000F72
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PhysicsScene2D>.NativeClassPtr, ref this));
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002D84 File Offset: 0x00000F84
		public static bool operator ==(PhysicsScene2D lhs, PhysicsScene2D rhs)
		{
			return lhs.m_Handle == rhs.m_Handle;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002DA4 File Offset: 0x00000FA4
		public static bool operator !=(PhysicsScene2D lhs, PhysicsScene2D rhs)
		{
			return lhs.m_Handle != rhs.m_Handle;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002DC8 File Offset: 0x00000FC8
		public bool IsValid()
		{
			return PhysicsScene2D.IsValid_Internal(this);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002DE5 File Offset: 0x00000FE5
		public static bool IsValid_Internal(PhysicsScene2D physicsScene)
		{
			return PhysicsScene2D.IsValid_Internal_Injected(ref physicsScene);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002DF0 File Offset: 0x00000FF0
		public bool IsEmpty()
		{
			bool flag = this.IsValid();
			if (flag)
			{
				return PhysicsScene2D.IsEmpty_Internal(this);
			}
			throw new InvalidOperationException("Cannot check if physics scene is empty as it is invalid.");
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002E22 File Offset: 0x00001022
		public static bool IsEmpty_Internal(PhysicsScene2D physicsScene)
		{
			return PhysicsScene2D.IsEmpty_Internal_Injected(ref physicsScene);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002E2C File Offset: 0x0000102C
		public bool Simulate(float step)
		{
			bool flag = this.IsValid();
			if (flag)
			{
				return Physics2D.Simulate_Internal(this, step);
			}
			throw new InvalidOperationException("Cannot simulate the physics scene as it is invalid.");
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002E60 File Offset: 0x00001060
		public RaycastHit2D Linecast(Vector2 start, Vector2 end, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.Linecast_Internal(this, start, end, contactFilter2D);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002E94 File Offset: 0x00001094
		public RaycastHit2D Linecast(Vector2 start, Vector2 end, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.Linecast_Internal(this, start, end, contactFilter);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002EB4 File Offset: 0x000010B4
		public static RaycastHit2D Linecast_Internal(PhysicsScene2D physicsScene, Vector2 start, Vector2 end, ContactFilter2D contactFilter)
		{
			RaycastHit2D raycastHit2D;
			PhysicsScene2D.Linecast_Internal_Injected(ref physicsScene, ref start, ref end, ref contactFilter, out raycastHit2D);
			return raycastHit2D;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002ED4 File Offset: 0x000010D4
		public int Linecast(Vector2 start, Vector2 end, Il2CppStructArray<RaycastHit2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.LinecastArray_Internal(this, start, end, contactFilter2D, results);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002F08 File Offset: 0x00001108
		public int Linecast(Vector2 start, Vector2 end, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.LinecastArray_Internal(this, start, end, contactFilter, results);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002F2A File Offset: 0x0000112A
		public static int LinecastArray_Internal(PhysicsScene2D physicsScene, Vector2 start, Vector2 end, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.LinecastArray_Internal_Injected(ref physicsScene, ref start, ref end, ref contactFilter, results);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002F3C File Offset: 0x0000113C
		public int Linecast(Vector2 start, Vector2 end, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.LinecastNonAllocList_Internal(this, start, end, contactFilter, results);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002F5E File Offset: 0x0000115E
		public static int LinecastNonAllocList_Internal(PhysicsScene2D physicsScene, Vector2 start, Vector2 end, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.LinecastNonAllocList_Internal_Injected(ref physicsScene, ref start, ref end, ref contactFilter, results);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002F70 File Offset: 0x00001170
		public int Raycast(Vector2 origin, Vector2 direction, float distance, Il2CppStructArray<RaycastHit2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.RaycastArray_Internal(this, origin, direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002FA8 File Offset: 0x000011A8
		public RaycastHit2D CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.CircleCast_Internal(this, origin, radius, direction, distance, contactFilter2D);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002FE0 File Offset: 0x000011E0
		public RaycastHit2D CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.CircleCast_Internal(this, origin, radius, direction, distance, contactFilter);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003004 File Offset: 0x00001204
		public static RaycastHit2D CircleCast_Internal(PhysicsScene2D physicsScene, Vector2 origin, float radius, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			RaycastHit2D raycastHit2D;
			PhysicsScene2D.CircleCast_Internal_Injected(ref physicsScene, ref origin, radius, ref direction, distance, ref contactFilter, out raycastHit2D);
			return raycastHit2D;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003024 File Offset: 0x00001224
		public int CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, Il2CppStructArray<RaycastHit2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.CircleCastArray_Internal(this, origin, radius, direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000305C File Offset: 0x0000125C
		public int CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.CircleCastArray_Internal(this, origin, radius, direction, distance, contactFilter, results);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003082 File Offset: 0x00001282
		public static int CircleCastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, float radius, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.CircleCastArray_Internal_Injected(ref physicsScene, ref origin, radius, ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003098 File Offset: 0x00001298
		public int CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.CircleCastList_Internal(this, origin, radius, direction, distance, contactFilter, results);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000030BE File Offset: 0x000012BE
		public static int CircleCastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, float radius, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.CircleCastList_Internal_Injected(ref physicsScene, ref origin, radius, ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000030D4 File Offset: 0x000012D4
		public RaycastHit2D BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.BoxCast_Internal(this, origin, size, angle, direction, distance, contactFilter2D);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000310C File Offset: 0x0000130C
		public RaycastHit2D BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.BoxCast_Internal(this, origin, size, angle, direction, distance, contactFilter);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003134 File Offset: 0x00001334
		public static RaycastHit2D BoxCast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			RaycastHit2D raycastHit2D;
			PhysicsScene2D.BoxCast_Internal_Injected(ref physicsScene, ref origin, ref size, angle, ref direction, distance, ref contactFilter, out raycastHit2D);
			return raycastHit2D;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003158 File Offset: 0x00001358
		public int BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, Il2CppStructArray<RaycastHit2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.BoxCastArray_Internal(this, origin, size, angle, direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003194 File Offset: 0x00001394
		public int BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.BoxCastArray_Internal(this, origin, size, angle, direction, distance, contactFilter, results);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000031BC File Offset: 0x000013BC
		public static int BoxCastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.BoxCastArray_Internal_Injected(ref physicsScene, ref origin, ref size, angle, ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000031D4 File Offset: 0x000013D4
		public int BoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.BoxCastList_Internal(this, origin, size, angle, direction, distance, contactFilter, results);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000031FC File Offset: 0x000013FC
		public static int BoxCastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.BoxCastList_Internal_Injected(ref physicsScene, ref origin, ref size, angle, ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003214 File Offset: 0x00001414
		public RaycastHit2D CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.CapsuleCast_Internal(this, origin, size, capsuleDirection, angle, direction, distance, contactFilter2D);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003250 File Offset: 0x00001450
		public RaycastHit2D CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.CapsuleCast_Internal(this, origin, size, capsuleDirection, angle, direction, distance, contactFilter);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003278 File Offset: 0x00001478
		public static RaycastHit2D CapsuleCast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			RaycastHit2D raycastHit2D;
			PhysicsScene2D.CapsuleCast_Internal_Injected(ref physicsScene, ref origin, ref size, capsuleDirection, angle, ref direction, distance, ref contactFilter, out raycastHit2D);
			return raycastHit2D;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000329C File Offset: 0x0000149C
		public int CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, Il2CppStructArray<RaycastHit2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.CapsuleCastArray_Internal(this, origin, size, capsuleDirection, angle, direction, distance, contactFilter2D, results);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000032D8 File Offset: 0x000014D8
		public int CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.CapsuleCastArray_Internal(this, origin, size, capsuleDirection, angle, direction, distance, contactFilter, results);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003304 File Offset: 0x00001504
		public static int CapsuleCastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.CapsuleCastArray_Internal_Injected(ref physicsScene, ref origin, ref size, capsuleDirection, angle, ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003328 File Offset: 0x00001528
		public int CapsuleCast(Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.CapsuleCastList_Internal(this, origin, size, capsuleDirection, angle, direction, distance, contactFilter, results);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003354 File Offset: 0x00001554
		public static int CapsuleCastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 size, CapsuleDirection2D capsuleDirection, float angle, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.CapsuleCastList_Internal_Injected(ref physicsScene, ref origin, ref size, capsuleDirection, angle, ref direction, distance, ref contactFilter, results);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003378 File Offset: 0x00001578
		public RaycastHit2D GetRayIntersection(Ray ray, float distance, [Optional] int layerMask)
		{
			return PhysicsScene2D.GetRayIntersection_Internal(this, ray.origin, ray.direction, distance, layerMask);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000033A8 File Offset: 0x000015A8
		public static RaycastHit2D GetRayIntersection_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask)
		{
			RaycastHit2D raycastHit2D;
			PhysicsScene2D.GetRayIntersection_Internal_Injected(ref physicsScene, ref origin, ref direction, distance, layerMask, out raycastHit2D);
			return raycastHit2D;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000033C6 File Offset: 0x000015C6
		public static int GetRayIntersectionList_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.GetRayIntersectionList_Internal_Injected(ref physicsScene, ref origin, ref direction, distance, layerMask, results);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000033D8 File Offset: 0x000015D8
		public Collider2D OverlapPoint(Vector2 point, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapPoint_Internal(this, point, contactFilter2D);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003408 File Offset: 0x00001608
		public Collider2D OverlapPoint(Vector2 point, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapPoint_Internal(this, point, contactFilter);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003427 File Offset: 0x00001627
		public static Collider2D OverlapPoint_Internal(PhysicsScene2D physicsScene, Vector2 point, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapPoint_Internal_Injected(ref physicsScene, ref point, ref contactFilter);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003434 File Offset: 0x00001634
		public int OverlapPoint(Vector2 point, Il2CppReferenceArray<Collider2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapPointArray_Internal(this, point, contactFilter2D, results);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003468 File Offset: 0x00001668
		public int OverlapPoint(Vector2 point, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapPointArray_Internal(this, point, contactFilter, results);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003488 File Offset: 0x00001688
		public static int OverlapPointArray_Internal(PhysicsScene2D physicsScene, Vector2 point, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapPointArray_Internal_Injected(ref physicsScene, ref point, ref contactFilter, results);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003498 File Offset: 0x00001698
		public int OverlapPoint(Vector2 point, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapPointList_Internal(this, point, contactFilter, results);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000034B8 File Offset: 0x000016B8
		public static int OverlapPointList_Internal(PhysicsScene2D physicsScene, Vector2 point, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapPointList_Internal_Injected(ref physicsScene, ref point, ref contactFilter, results);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000034C8 File Offset: 0x000016C8
		public Collider2D OverlapCircle(Vector2 point, float radius, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapCircle_Internal(this, point, radius, contactFilter2D);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000034FC File Offset: 0x000016FC
		public Collider2D OverlapCircle(Vector2 point, float radius, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapCircle_Internal(this, point, radius, contactFilter);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000351C File Offset: 0x0000171C
		public static Collider2D OverlapCircle_Internal(PhysicsScene2D physicsScene, Vector2 point, float radius, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapCircle_Internal_Injected(ref physicsScene, ref point, radius, ref contactFilter);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000352C File Offset: 0x0000172C
		public int OverlapCircle(Vector2 point, float radius, Il2CppReferenceArray<Collider2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapCircleArray_Internal(this, point, radius, contactFilter2D, results);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003560 File Offset: 0x00001760
		public int OverlapCircle(Vector2 point, float radius, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCircleArray_Internal(this, point, radius, contactFilter, results);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003582 File Offset: 0x00001782
		public static int OverlapCircleArray_Internal(PhysicsScene2D physicsScene, Vector2 point, float radius, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCircleArray_Internal_Injected(ref physicsScene, ref point, radius, ref contactFilter, results);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003594 File Offset: 0x00001794
		public int OverlapCircle(Vector2 point, float radius, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCircleList_Internal(this, point, radius, contactFilter, results);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000035B6 File Offset: 0x000017B6
		public static int OverlapCircleList_Internal(PhysicsScene2D physicsScene, Vector2 point, float radius, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCircleList_Internal_Injected(ref physicsScene, ref point, radius, ref contactFilter, results);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000035C8 File Offset: 0x000017C8
		public Collider2D OverlapBox(Vector2 point, Vector2 size, float angle, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapBox_Internal(this, point, size, angle, contactFilter2D);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000035FC File Offset: 0x000017FC
		public Collider2D OverlapBox(Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapBox_Internal(this, point, size, angle, contactFilter);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000361E File Offset: 0x0000181E
		public static Collider2D OverlapBox_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapBox_Internal_Injected(ref physicsScene, ref point, ref size, angle, ref contactFilter);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003630 File Offset: 0x00001830
		public int OverlapBox(Vector2 point, Vector2 size, float angle, Il2CppReferenceArray<Collider2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapBoxArray_Internal(this, point, size, angle, contactFilter2D, results);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003668 File Offset: 0x00001868
		public int OverlapBox(Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapBoxArray_Internal(this, point, size, angle, contactFilter, results);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000368C File Offset: 0x0000188C
		public static int OverlapBoxArray_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapBoxArray_Internal_Injected(ref physicsScene, ref point, ref size, angle, ref contactFilter, results);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000036A0 File Offset: 0x000018A0
		public int OverlapBox(Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapBoxList_Internal(this, point, size, angle, contactFilter, results);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000036C4 File Offset: 0x000018C4
		public static int OverlapBoxList_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapBoxList_Internal_Injected(ref physicsScene, ref point, ref size, angle, ref contactFilter, results);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000036D8 File Offset: 0x000018D8
		public Collider2D OverlapArea(Vector2 pointA, Vector2 pointB, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return this.OverlapAreaToBoxArray_Internal(pointA, pointB, contactFilter2D);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003704 File Offset: 0x00001904
		public Collider2D OverlapArea(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter)
		{
			return this.OverlapAreaToBoxArray_Internal(pointA, pointB, contactFilter);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003720 File Offset: 0x00001920
		public Collider2D OverlapAreaToBoxArray_Internal(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter)
		{
			Vector2 vector = (pointA + pointB) * 0.5f;
			Vector2 vector2 = new Vector2(Mathf.Abs(pointA.x - pointB.x), Math.Abs(pointA.y - pointB.y));
			return this.OverlapBox(vector, vector2, 0f, contactFilter);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003780 File Offset: 0x00001980
		public int OverlapArea(Vector2 pointA, Vector2 pointB, Il2CppReferenceArray<Collider2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return this.OverlapAreaToBoxArray_Internal(pointA, pointB, contactFilter2D, results);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000037B0 File Offset: 0x000019B0
		public int OverlapArea(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return this.OverlapAreaToBoxArray_Internal(pointA, pointB, contactFilter, results);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000037D0 File Offset: 0x000019D0
		public int OverlapAreaToBoxArray_Internal(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			Vector2 vector = (pointA + pointB) * 0.5f;
			Vector2 vector2 = new Vector2(Mathf.Abs(pointA.x - pointB.x), Math.Abs(pointA.y - pointB.y));
			return this.OverlapBox(vector, vector2, 0f, contactFilter, results);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003830 File Offset: 0x00001A30
		public int OverlapArea(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return this.OverlapAreaToBoxList_Internal(pointA, pointB, contactFilter, results);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003850 File Offset: 0x00001A50
		public int OverlapAreaToBoxList_Internal(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			Vector2 vector = (pointA + pointB) * 0.5f;
			Vector2 vector2 = new Vector2(Mathf.Abs(pointA.x - pointB.x), Math.Abs(pointA.y - pointB.y));
			return this.OverlapBox(vector, vector2, 0f, contactFilter, results);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000038B0 File Offset: 0x00001AB0
		public Collider2D OverlapCapsule(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapCapsule_Internal(this, point, size, direction, angle, contactFilter2D);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000038E8 File Offset: 0x00001AE8
		public Collider2D OverlapCapsule(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapCapsule_Internal(this, point, size, direction, angle, contactFilter);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000390C File Offset: 0x00001B0C
		public static Collider2D OverlapCapsule_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, ContactFilter2D contactFilter)
		{
			return PhysicsScene2D.OverlapCapsule_Internal_Injected(ref physicsScene, ref point, ref size, direction, angle, ref contactFilter);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003920 File Offset: 0x00001B20
		public int OverlapCapsule(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, Il2CppReferenceArray<Collider2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapCapsuleArray_Internal(this, point, size, direction, angle, contactFilter2D, results);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003958 File Offset: 0x00001B58
		public int OverlapCapsule(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCapsuleArray_Internal(this, point, size, direction, angle, contactFilter, results);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000397E File Offset: 0x00001B7E
		public static int OverlapCapsuleArray_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCapsuleArray_Internal_Injected(ref physicsScene, ref point, ref size, direction, angle, ref contactFilter, results);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003994 File Offset: 0x00001B94
		public int OverlapCapsule(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCapsuleList_Internal(this, point, size, direction, angle, contactFilter, results);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000039BA File Offset: 0x00001BBA
		public static int OverlapCapsuleList_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCapsuleList_Internal_Injected(ref physicsScene, ref point, ref size, direction, angle, ref contactFilter, results);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000039D0 File Offset: 0x00001BD0
		public static int OverlapCollider(Collider2D collider, Il2CppReferenceArray<Collider2D> results, [Optional] int layerMask)
		{
			ContactFilter2D contactFilter2D = ContactFilter2D.CreateLegacyFilter(layerMask, float.NegativeInfinity, float.PositiveInfinity);
			return PhysicsScene2D.OverlapColliderArray_Internal(collider, contactFilter2D, results);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000039FC File Offset: 0x00001BFC
		public static int OverlapCollider(Collider2D collider, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapColliderArray_Internal(collider, contactFilter, results);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003A16 File Offset: 0x00001C16
		public static int OverlapColliderArray_Internal(Collider2D collider, ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapColliderArray_Internal_Injected(collider, ref contactFilter, results);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003A24 File Offset: 0x00001C24
		public static int OverlapCollider(Collider2D collider, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapColliderList_Internal(collider, contactFilter, results);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003A3E File Offset: 0x00001C3E
		public static int OverlapColliderList_Internal(Collider2D collider, ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapColliderList_Internal_Injected(collider, ref contactFilter, results);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003A49 File Offset: 0x00001C49
		public static bool IsValid_Internal_Injected(ref PhysicsScene2D physicsScene)
		{
			return PhysicsScene2D.IsValid_Internal_InjectedDelegateField(ref physicsScene);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003A59 File Offset: 0x00001C59
		public static bool IsEmpty_Internal_Injected(ref PhysicsScene2D physicsScene)
		{
			return PhysicsScene2D.IsEmpty_Internal_InjectedDelegateField(ref physicsScene);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003A69 File Offset: 0x00001C69
		public static void Linecast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 start, ref Vector2 end, ref ContactFilter2D contactFilter, out RaycastHit2D ret)
		{
			PhysicsScene2D.Linecast_Internal_InjectedDelegateField(ref physicsScene, ref start, ref end, ref contactFilter, out ret);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003A89 File Offset: 0x00001C89
		public static int LinecastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 start, ref Vector2 end, ref ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.LinecastArray_Internal_InjectedDelegateField(ref physicsScene, ref start, ref end, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003AAE File Offset: 0x00001CAE
		public static int LinecastNonAllocList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 start, ref Vector2 end, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.LinecastNonAllocList_Internal_InjectedDelegateField(ref physicsScene, ref start, ref end, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003AD3 File Offset: 0x00001CD3
		public static void CircleCast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, float radius, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D ret)
		{
			PhysicsScene2D.CircleCast_Internal_InjectedDelegateField(ref physicsScene, ref origin, radius, ref direction, distance, ref contactFilter, out ret);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003AFB File Offset: 0x00001CFB
		public static int CircleCastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, float radius, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.CircleCastArray_Internal_InjectedDelegateField(ref physicsScene, ref origin, radius, ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003B28 File Offset: 0x00001D28
		public static int CircleCastList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, float radius, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.CircleCastList_Internal_InjectedDelegateField(ref physicsScene, ref origin, radius, ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003B58 File Offset: 0x00001D58
		public static void BoxCast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 size, float angle, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D ret)
		{
			PhysicsScene2D.BoxCast_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref size, angle, ref direction, distance, ref contactFilter, out ret);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003B90 File Offset: 0x00001D90
		public static int BoxCastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 size, float angle, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.BoxCastArray_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref size, angle, ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003BCC File Offset: 0x00001DCC
		public static int BoxCastList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 size, float angle, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.BoxCastList_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref size, angle, ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003C08 File Offset: 0x00001E08
		public static void CapsuleCast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 size, CapsuleDirection2D capsuleDirection, float angle, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D ret)
		{
			PhysicsScene2D.CapsuleCast_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref size, capsuleDirection, angle, ref direction, distance, ref contactFilter, out ret);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003C44 File Offset: 0x00001E44
		public static int CapsuleCastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 size, CapsuleDirection2D capsuleDirection, float angle, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, Il2CppStructArray<RaycastHit2D> results)
		{
			return PhysicsScene2D.CapsuleCastArray_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref size, capsuleDirection, angle, ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003C84 File Offset: 0x00001E84
		public static int CapsuleCastList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 size, CapsuleDirection2D capsuleDirection, float angle, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.CapsuleCastList_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref size, capsuleDirection, angle, ref direction, distance, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003CC4 File Offset: 0x00001EC4
		public static void GetRayIntersection_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask, out RaycastHit2D ret)
		{
			PhysicsScene2D.GetRayIntersection_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref direction, distance, layerMask, out ret);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003CE8 File Offset: 0x00001EE8
		public static int GetRayIntersectionList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask, List<RaycastHit2D> results)
		{
			return PhysicsScene2D.GetRayIntersectionList_Internal_InjectedDelegateField(ref physicsScene, ref origin, ref direction, distance, layerMask, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003D14 File Offset: 0x00001F14
		public static Collider2D OverlapPoint_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref ContactFilter2D contactFilter)
		{
			IntPtr intPtr = PhysicsScene2D.OverlapPoint_Internal_InjectedDelegateField(ref physicsScene, ref point, ref contactFilter);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider2D>(intPtr2) : null;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003D4F File Offset: 0x00001F4F
		public static int OverlapPointArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapPointArray_Internal_InjectedDelegateField(ref physicsScene, ref point, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003D70 File Offset: 0x00001F70
		public static int OverlapPointList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapPointList_Internal_InjectedDelegateField(ref physicsScene, ref point, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003D94 File Offset: 0x00001F94
		public static Collider2D OverlapCircle_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, float radius, ref ContactFilter2D contactFilter)
		{
			IntPtr intPtr = PhysicsScene2D.OverlapCircle_Internal_InjectedDelegateField(ref physicsScene, ref point, radius, ref contactFilter);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider2D>(intPtr2) : null;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003DD3 File Offset: 0x00001FD3
		public static int OverlapCircleArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, float radius, ref ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCircleArray_Internal_InjectedDelegateField(ref physicsScene, ref point, radius, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003DF8 File Offset: 0x00001FF8
		public static int OverlapCircleList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, float radius, ref ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCircleList_Internal_InjectedDelegateField(ref physicsScene, ref point, radius, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003E20 File Offset: 0x00002020
		public static Collider2D OverlapBox_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref Vector2 size, float angle, ref ContactFilter2D contactFilter)
		{
			IntPtr intPtr = PhysicsScene2D.OverlapBox_Internal_InjectedDelegateField(ref physicsScene, ref point, ref size, angle, ref contactFilter);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider2D>(intPtr2) : null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003E63 File Offset: 0x00002063
		public static int OverlapBoxArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref Vector2 size, float angle, ref ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapBoxArray_Internal_InjectedDelegateField(ref physicsScene, ref point, ref size, angle, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003E8C File Offset: 0x0000208C
		public static int OverlapBoxList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref Vector2 size, float angle, ref ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapBoxList_Internal_InjectedDelegateField(ref physicsScene, ref point, ref size, angle, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003EB8 File Offset: 0x000020B8
		public static Collider2D OverlapCapsule_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref Vector2 size, CapsuleDirection2D direction, float angle, ref ContactFilter2D contactFilter)
		{
			IntPtr intPtr = PhysicsScene2D.OverlapCapsule_Internal_InjectedDelegateField(ref physicsScene, ref point, ref size, direction, angle, ref contactFilter);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider2D>(intPtr2) : null;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003EFF File Offset: 0x000020FF
		public static int OverlapCapsuleArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref Vector2 size, CapsuleDirection2D direction, float angle, ref ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCapsuleArray_Internal_InjectedDelegateField(ref physicsScene, ref point, ref size, direction, angle, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003F2C File Offset: 0x0000212C
		public static int OverlapCapsuleList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref Vector2 size, CapsuleDirection2D direction, float angle, ref ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapCapsuleList_Internal_InjectedDelegateField(ref physicsScene, ref point, ref size, direction, angle, ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003F59 File Offset: 0x00002159
		public static int OverlapColliderArray_Internal_Injected(Collider2D collider, ref ContactFilter2D contactFilter, Il2CppReferenceArray<Collider2D> results)
		{
			return PhysicsScene2D.OverlapColliderArray_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(collider), ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003F7B File Offset: 0x0000217B
		public static int OverlapColliderList_Internal_Injected(Collider2D collider, ref ContactFilter2D contactFilter, List<Collider2D> results)
		{
			return PhysicsScene2D.OverlapColliderList_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(collider), ref contactFilter, IL2CPP.Il2CppObjectBaseToPtr(results));
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PhysicsScene2D_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_RaycastHit2D_Vector2_Vector2_Single_Int32_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_RaycastHit2D_Vector2_Vector2_Single_ContactFilter2D_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Internal_Private_Static_RaycastHit2D_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Int32_Vector2_Vector2_Single_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_RaycastArray_Internal_Private_Static_Int32_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Int32_Vector2_Vector2_Single_ContactFilter2D_List_1_RaycastHit2D_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_RaycastList_Internal_Private_Static_Int32_PhysicsScene2D_Vector2_Vector2_Single_ContactFilter2D_List_1_RaycastHit2D_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_GetRayIntersection_Public_Int32_Ray_Single_Il2CppStructArray_1_RaycastHit2D_Int32_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_GetRayIntersectionArray_Internal_Private_Static_Int32_PhysicsScene2D_Vector3_Vector3_Single_Int32_Il2CppStructArray_1_RaycastHit2D_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Internal_Injected_Private_Static_Void_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_byref_RaycastHit2D_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_RaycastArray_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_Il2CppStructArray_1_RaycastHit2D_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_RaycastList_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector2_byref_Vector2_Single_byref_ContactFilter2D_List_1_RaycastHit2D_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_GetRayIntersectionArray_Internal_Injected_Private_Static_Int32_byref_PhysicsScene2D_byref_Vector3_byref_Vector3_Single_Int32_Il2CppStructArray_1_RaycastHit2D_0;

		// Token: 0x04000013 RID: 19
		[FieldOffset(0)]
		public int m_Handle;

		// Token: 0x04000014 RID: 20
		private static readonly PhysicsScene2D.IsValid_Internal_InjectedDelegate IsValid_Internal_InjectedDelegateField;

		// Token: 0x04000015 RID: 21
		private static readonly PhysicsScene2D.IsEmpty_Internal_InjectedDelegate IsEmpty_Internal_InjectedDelegateField;

		// Token: 0x04000016 RID: 22
		private static readonly PhysicsScene2D.Linecast_Internal_InjectedDelegate Linecast_Internal_InjectedDelegateField;

		// Token: 0x04000017 RID: 23
		private static readonly PhysicsScene2D.LinecastArray_Internal_InjectedDelegate LinecastArray_Internal_InjectedDelegateField;

		// Token: 0x04000018 RID: 24
		private static readonly PhysicsScene2D.LinecastNonAllocList_Internal_InjectedDelegate LinecastNonAllocList_Internal_InjectedDelegateField;

		// Token: 0x04000019 RID: 25
		private static readonly PhysicsScene2D.CircleCast_Internal_InjectedDelegate CircleCast_Internal_InjectedDelegateField;

		// Token: 0x0400001A RID: 26
		private static readonly PhysicsScene2D.CircleCastArray_Internal_InjectedDelegate CircleCastArray_Internal_InjectedDelegateField;

		// Token: 0x0400001B RID: 27
		private static readonly PhysicsScene2D.CircleCastList_Internal_InjectedDelegate CircleCastList_Internal_InjectedDelegateField;

		// Token: 0x0400001C RID: 28
		private static readonly PhysicsScene2D.BoxCast_Internal_InjectedDelegate BoxCast_Internal_InjectedDelegateField;

		// Token: 0x0400001D RID: 29
		private static readonly PhysicsScene2D.BoxCastArray_Internal_InjectedDelegate BoxCastArray_Internal_InjectedDelegateField;

		// Token: 0x0400001E RID: 30
		private static readonly PhysicsScene2D.BoxCastList_Internal_InjectedDelegate BoxCastList_Internal_InjectedDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly PhysicsScene2D.CapsuleCast_Internal_InjectedDelegate CapsuleCast_Internal_InjectedDelegateField;

		// Token: 0x04000020 RID: 32
		private static readonly PhysicsScene2D.CapsuleCastArray_Internal_InjectedDelegate CapsuleCastArray_Internal_InjectedDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly PhysicsScene2D.CapsuleCastList_Internal_InjectedDelegate CapsuleCastList_Internal_InjectedDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly PhysicsScene2D.GetRayIntersection_Internal_InjectedDelegate GetRayIntersection_Internal_InjectedDelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly PhysicsScene2D.GetRayIntersectionList_Internal_InjectedDelegate GetRayIntersectionList_Internal_InjectedDelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly PhysicsScene2D.OverlapPoint_Internal_InjectedDelegate OverlapPoint_Internal_InjectedDelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly PhysicsScene2D.OverlapPointArray_Internal_InjectedDelegate OverlapPointArray_Internal_InjectedDelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly PhysicsScene2D.OverlapPointList_Internal_InjectedDelegate OverlapPointList_Internal_InjectedDelegateField;

		// Token: 0x04000027 RID: 39
		private static readonly PhysicsScene2D.OverlapCircle_Internal_InjectedDelegate OverlapCircle_Internal_InjectedDelegateField;

		// Token: 0x04000028 RID: 40
		private static readonly PhysicsScene2D.OverlapCircleArray_Internal_InjectedDelegate OverlapCircleArray_Internal_InjectedDelegateField;

		// Token: 0x04000029 RID: 41
		private static readonly PhysicsScene2D.OverlapCircleList_Internal_InjectedDelegate OverlapCircleList_Internal_InjectedDelegateField;

		// Token: 0x0400002A RID: 42
		private static readonly PhysicsScene2D.OverlapBox_Internal_InjectedDelegate OverlapBox_Internal_InjectedDelegateField;

		// Token: 0x0400002B RID: 43
		private static readonly PhysicsScene2D.OverlapBoxArray_Internal_InjectedDelegate OverlapBoxArray_Internal_InjectedDelegateField;

		// Token: 0x0400002C RID: 44
		private static readonly PhysicsScene2D.OverlapBoxList_Internal_InjectedDelegate OverlapBoxList_Internal_InjectedDelegateField;

		// Token: 0x0400002D RID: 45
		private static readonly PhysicsScene2D.OverlapCapsule_Internal_InjectedDelegate OverlapCapsule_Internal_InjectedDelegateField;

		// Token: 0x0400002E RID: 46
		private static readonly PhysicsScene2D.OverlapCapsuleArray_Internal_InjectedDelegate OverlapCapsuleArray_Internal_InjectedDelegateField;

		// Token: 0x0400002F RID: 47
		private static readonly PhysicsScene2D.OverlapCapsuleList_Internal_InjectedDelegate OverlapCapsuleList_Internal_InjectedDelegateField;

		// Token: 0x04000030 RID: 48
		private static readonly PhysicsScene2D.OverlapColliderArray_Internal_InjectedDelegate OverlapColliderArray_Internal_InjectedDelegateField;

		// Token: 0x04000031 RID: 49
		private static readonly PhysicsScene2D.OverlapColliderList_Internal_InjectedDelegate OverlapColliderList_Internal_InjectedDelegateField;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x0600008B RID: 139
		private delegate bool IsValid_Internal_InjectedDelegate(IntPtr physicsScene);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600008D RID: 141
		private delegate bool IsEmpty_Internal_InjectedDelegate(IntPtr physicsScene);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600008F RID: 143
		private delegate void Linecast_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr start, IntPtr end, IntPtr contactFilter, [Out] IntPtr ret);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000091 RID: 145
		private delegate int LinecastArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr start, IntPtr end, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000093 RID: 147
		private delegate int LinecastNonAllocList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr start, IntPtr end, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000095 RID: 149
		private delegate void CircleCast_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, float radius, IntPtr direction, float distance, IntPtr contactFilter, [Out] IntPtr ret);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000097 RID: 151
		private delegate int CircleCastArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, float radius, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000099 RID: 153
		private delegate int CircleCastList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, float radius, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x0600009B RID: 155
		private delegate void BoxCast_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr size, float angle, IntPtr direction, float distance, IntPtr contactFilter, [Out] IntPtr ret);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600009D RID: 157
		private delegate int BoxCastArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr size, float angle, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600009F RID: 159
		private delegate int BoxCastList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr size, float angle, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x060000A1 RID: 161
		private delegate void CapsuleCast_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr size, CapsuleDirection2D capsuleDirection, float angle, IntPtr direction, float distance, IntPtr contactFilter, [Out] IntPtr ret);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x060000A3 RID: 163
		private delegate int CapsuleCastArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr size, CapsuleDirection2D capsuleDirection, float angle, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x060000A5 RID: 165
		private delegate int CapsuleCastList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr size, CapsuleDirection2D capsuleDirection, float angle, IntPtr direction, float distance, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x060000A7 RID: 167
		private delegate void GetRayIntersection_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr direction, float distance, int layerMask, [Out] IntPtr ret);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x060000A9 RID: 169
		private delegate int GetRayIntersectionList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr origin, IntPtr direction, float distance, int layerMask, IntPtr results);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x060000AB RID: 171
		private delegate IntPtr OverlapPoint_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr contactFilter);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x060000AD RID: 173
		private delegate int OverlapPointArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000AF RID: 175
		private delegate int OverlapPointList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x060000B1 RID: 177
		private delegate IntPtr OverlapCircle_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, float radius, IntPtr contactFilter);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x060000B3 RID: 179
		private delegate int OverlapCircleArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, float radius, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x060000B5 RID: 181
		private delegate int OverlapCircleList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, float radius, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060000B7 RID: 183
		private delegate IntPtr OverlapBox_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr size, float angle, IntPtr contactFilter);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000B9 RID: 185
		private delegate int OverlapBoxArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr size, float angle, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000BB RID: 187
		private delegate int OverlapBoxList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr size, float angle, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000BD RID: 189
		private delegate IntPtr OverlapCapsule_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr size, CapsuleDirection2D direction, float angle, IntPtr contactFilter);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060000BF RID: 191
		private delegate int OverlapCapsuleArray_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr size, CapsuleDirection2D direction, float angle, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000C1 RID: 193
		private delegate int OverlapCapsuleList_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point, IntPtr size, CapsuleDirection2D direction, float angle, IntPtr contactFilter, IntPtr results);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000C3 RID: 195
		private delegate int OverlapColliderArray_Internal_InjectedDelegate(IntPtr collider, IntPtr contactFilter, IntPtr results);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000C5 RID: 197
		private delegate int OverlapColliderList_Internal_InjectedDelegate(IntPtr collider, IntPtr contactFilter, IntPtr results);
	}
}
