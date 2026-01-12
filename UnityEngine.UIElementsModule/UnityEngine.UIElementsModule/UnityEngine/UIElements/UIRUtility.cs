using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000260 RID: 608
	public static class UIRUtility : Object
	{
		// Token: 0x06001F78 RID: 8056 RVA: 0x0009361C File Offset: 0x0009181C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654742, XrefRangeEnd = 654747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShapeWindingIsClockwise(int maskDepth, int stencilRef)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maskDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilRef;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_ShapeWindingIsClockwise_Public_Static_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x00093684 File Offset: 0x00091884
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 654757, RefRangeEnd = 654759, XrefRangeStart = 654747, XrefRangeEnd = 654757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsRoundRect(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_IsRoundRect_Public_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x000936DC File Offset: 0x000918DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 654766, RefRangeEnd = 654769, XrefRangeStart = 654759, XrefRangeEnd = 654766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsVectorImageBackground(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_IsVectorImageBackground_Public_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x00093734 File Offset: 0x00091934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 654773, RefRangeEnd = 654774, XrefRangeStart = 654769, XrefRangeEnd = 654773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsElementSelfHidden(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_IsElementSelfHidden_Public_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x0009378C File Offset: 0x0009198C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 654784, RefRangeEnd = 654803, XrefRangeStart = 654774, XrefRangeEnd = 654784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Destroy(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x000937D8 File Offset: 0x000919D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 654803, RefRangeEnd = 654805, XrefRangeStart = 654803, XrefRangeEnd = 654803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPrevPow2(int n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_GetPrevPow2_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x0009382C File Offset: 0x00091A2C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 654805, RefRangeEnd = 654809, XrefRangeStart = 654805, XrefRangeEnd = 654805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetNextPow2(int n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_GetNextPow2_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x00093880 File Offset: 0x00091A80
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 654809, RefRangeEnd = 654813, XrefRangeStart = 654809, XrefRangeEnd = 654809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetNextPow2Exp(int n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRUtility.NativeMethodInfoPtr_GetNextPow2Exp_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x000938D4 File Offset: 0x00091AD4
		// Note: this type is marked as 'beforefieldinit'.
		static UIRUtility()
		{
			Il2CppClassPointerStore<UIRUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIRUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr);
			UIRUtility.NativeFieldInfoPtr_k_DefaultShaderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, "k_DefaultShaderName");
			UIRUtility.NativeFieldInfoPtr_k_DefaultWorldSpaceShaderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, "k_DefaultWorldSpaceShaderName");
			UIRUtility.NativeMethodInfoPtr_ShapeWindingIsClockwise_Public_Static_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666906);
			UIRUtility.NativeMethodInfoPtr_IsRoundRect_Public_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666907);
			UIRUtility.NativeMethodInfoPtr_IsVectorImageBackground_Public_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666908);
			UIRUtility.NativeMethodInfoPtr_IsElementSelfHidden_Public_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666909);
			UIRUtility.NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666910);
			UIRUtility.NativeMethodInfoPtr_GetPrevPow2_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666911);
			UIRUtility.NativeMethodInfoPtr_GetNextPow2_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666912);
			UIRUtility.NativeMethodInfoPtr_GetNextPow2Exp_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRUtility>.NativeClassPtr, 100666913);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIRUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x000939CC File Offset: 0x00091BCC
		// (set) Token: 0x06001F83 RID: 8067 RVA: 0x000939EC File Offset: 0x00091BEC
		public unsafe static string k_DefaultShaderName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIRUtility.NativeFieldInfoPtr_k_DefaultShaderName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRUtility.NativeFieldInfoPtr_k_DefaultShaderName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x00093A04 File Offset: 0x00091C04
		// (set) Token: 0x06001F85 RID: 8069 RVA: 0x00093A24 File Offset: 0x00091C24
		public unsafe static string k_DefaultWorldSpaceShaderName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIRUtility.NativeFieldInfoPtr_k_DefaultWorldSpaceShaderName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRUtility.NativeFieldInfoPtr_k_DefaultWorldSpaceShaderName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00093A3C File Offset: 0x00091C3C
		public static Vector4 ToVector4(Rect rc)
		{
			return new Vector4(rc.xMin, rc.yMin, rc.xMax, rc.yMax);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x00093A70 File Offset: 0x00091C70
		public static void Multiply2D(Quaternion rotation, ref Vector2 point)
		{
			float num = rotation.z * 2f;
			float num2 = 1f - rotation.z * num;
			float num3 = rotation.w * num;
			point = new Vector2(num2 * point.x - num3 * point.y, num3 * point.x + num2 * point.y);
		}

		// Token: 0x0400158D RID: 5517
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultShaderName;

		// Token: 0x0400158E RID: 5518
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultWorldSpaceShaderName;

		// Token: 0x0400158F RID: 5519
		private static readonly IntPtr NativeMethodInfoPtr_ShapeWindingIsClockwise_Public_Static_Boolean_Int32_Int32_0;

		// Token: 0x04001590 RID: 5520
		private static readonly IntPtr NativeMethodInfoPtr_IsRoundRect_Public_Static_Boolean_VisualElement_0;

		// Token: 0x04001591 RID: 5521
		private static readonly IntPtr NativeMethodInfoPtr_IsVectorImageBackground_Public_Static_Boolean_VisualElement_0;

		// Token: 0x04001592 RID: 5522
		private static readonly IntPtr NativeMethodInfoPtr_IsElementSelfHidden_Public_Static_Boolean_VisualElement_0;

		// Token: 0x04001593 RID: 5523
		private static readonly IntPtr NativeMethodInfoPtr_Destroy_Public_Static_Void_Object_0;

		// Token: 0x04001594 RID: 5524
		private static readonly IntPtr NativeMethodInfoPtr_GetPrevPow2_Public_Static_Int32_Int32_0;

		// Token: 0x04001595 RID: 5525
		private static readonly IntPtr NativeMethodInfoPtr_GetNextPow2_Public_Static_Int32_Int32_0;

		// Token: 0x04001596 RID: 5526
		private static readonly IntPtr NativeMethodInfoPtr_GetNextPow2Exp_Public_Static_Int32_Int32_0;
	}
}
