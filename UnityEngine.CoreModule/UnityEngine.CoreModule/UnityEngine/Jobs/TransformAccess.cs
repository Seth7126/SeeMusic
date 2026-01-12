using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Jobs
{
	// Token: 0x020006C2 RID: 1730
	[StructLayout(2)]
	public struct TransformAccess
	{
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x000732F4 File Offset: 0x000714F4
		// (set) Token: 0x06002423 RID: 9251 RVA: 0x00073732 File Offset: 0x00071932
		public unsafe Vector3 position
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 836941, RefRangeEnd = 836943, XrefRangeStart = 836939, XrefRangeEnd = 836941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_get_position_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				TransformAccess.SetPosition(ref this, ref value);
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600241A RID: 9242 RVA: 0x00073338 File Offset: 0x00071538
		// (set) Token: 0x06002424 RID: 9252 RVA: 0x0007373E File Offset: 0x0007193E
		public unsafe Quaternion rotation
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 836945, RefRangeEnd = 836948, XrefRangeStart = 836943, XrefRangeEnd = 836945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				TransformAccess.SetRotation(ref this, ref value);
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x0007337C File Offset: 0x0007157C
		// (set) Token: 0x06002429 RID: 9257 RVA: 0x0007379C File Offset: 0x0007199C
		public unsafe Vector3 localScale
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 836950, RefRangeEnd = 836952, XrefRangeStart = 836948, XrefRangeEnd = 836950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_get_localScale_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				TransformAccess.SetLocalScale(ref this, ref value);
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x000733C0 File Offset: 0x000715C0
		public unsafe Matrix4x4 localToWorldMatrix
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 836954, RefRangeEnd = 836955, XrefRangeStart = 836952, XrefRangeEnd = 836954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x00073404 File Offset: 0x00071604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836955, XrefRangeEnd = 836957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetPosition(ref TransformAccess access, out Vector3 p)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &access;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_GetPosition_Private_Static_Void_byref_TransformAccess_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x00073460 File Offset: 0x00071660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836957, XrefRangeEnd = 836959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetRotation(ref TransformAccess access, out Quaternion r)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &access;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_GetRotation_Private_Static_Void_byref_TransformAccess_byref_Quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000734BC File Offset: 0x000716BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836959, XrefRangeEnd = 836961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetLocalScale(ref TransformAccess access, out Vector3 r)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &access;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_GetLocalScale_Private_Static_Void_byref_TransformAccess_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x00073518 File Offset: 0x00071718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836961, XrefRangeEnd = 836963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetLocalToWorldMatrix(ref TransformAccess access, out Matrix4x4 m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &access;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransformAccess.NativeMethodInfoPtr_GetLocalToWorldMatrix_Private_Static_Void_byref_TransformAccess_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x00073574 File Offset: 0x00071774
		// Note: this type is marked as 'beforefieldinit'.
		static TransformAccess()
		{
			Il2CppClassPointerStore<TransformAccess>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Jobs", "TransformAccess");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr);
			TransformAccess.NativeFieldInfoPtr_hierarchy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, "hierarchy");
			TransformAccess.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, "index");
			TransformAccess.NativeMethodInfoPtr_get_position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100665995);
			TransformAccess.NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100665996);
			TransformAccess.NativeMethodInfoPtr_get_localScale_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100665997);
			TransformAccess.NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100665998);
			TransformAccess.NativeMethodInfoPtr_GetPosition_Private_Static_Void_byref_TransformAccess_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100665999);
			TransformAccess.NativeMethodInfoPtr_GetRotation_Private_Static_Void_byref_TransformAccess_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100666000);
			TransformAccess.NativeMethodInfoPtr_GetLocalScale_Private_Static_Void_byref_TransformAccess_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100666001);
			TransformAccess.NativeMethodInfoPtr_GetLocalToWorldMatrix_Private_Static_Void_byref_TransformAccess_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, 100666002);
			TransformAccess.SetPositionAndRotation_InternalDelegateField = IL2CPP.ResolveICall<TransformAccess.SetPositionAndRotation_InternalDelegate>("UnityEngine.Jobs.TransformAccess::SetPositionAndRotation_Internal");
			TransformAccess.SetLocalPositionAndRotation_InternalDelegateField = IL2CPP.ResolveICall<TransformAccess.SetLocalPositionAndRotation_InternalDelegate>("UnityEngine.Jobs.TransformAccess::SetLocalPositionAndRotation_Internal");
			TransformAccess.GetPositionAndRotation_InternalDelegateField = IL2CPP.ResolveICall<TransformAccess.GetPositionAndRotation_InternalDelegate>("UnityEngine.Jobs.TransformAccess::GetPositionAndRotation_Internal");
			TransformAccess.GetLocalPositionAndRotation_InternalDelegateField = IL2CPP.ResolveICall<TransformAccess.GetLocalPositionAndRotation_InternalDelegate>("UnityEngine.Jobs.TransformAccess::GetLocalPositionAndRotation_Internal");
			TransformAccess.SetPositionDelegateField = IL2CPP.ResolveICall<TransformAccess.SetPositionDelegate>("UnityEngine.Jobs.TransformAccess::SetPosition");
			TransformAccess.SetRotationDelegateField = IL2CPP.ResolveICall<TransformAccess.SetRotationDelegate>("UnityEngine.Jobs.TransformAccess::SetRotation");
			TransformAccess.GetLocalPositionDelegateField = IL2CPP.ResolveICall<TransformAccess.GetLocalPositionDelegate>("UnityEngine.Jobs.TransformAccess::GetLocalPosition");
			TransformAccess.SetLocalPositionDelegateField = IL2CPP.ResolveICall<TransformAccess.SetLocalPositionDelegate>("UnityEngine.Jobs.TransformAccess::SetLocalPosition");
			TransformAccess.GetLocalRotationDelegateField = IL2CPP.ResolveICall<TransformAccess.GetLocalRotationDelegate>("UnityEngine.Jobs.TransformAccess::GetLocalRotation");
			TransformAccess.SetLocalRotationDelegateField = IL2CPP.ResolveICall<TransformAccess.SetLocalRotationDelegate>("UnityEngine.Jobs.TransformAccess::SetLocalRotation");
			TransformAccess.SetLocalScaleDelegateField = IL2CPP.ResolveICall<TransformAccess.SetLocalScaleDelegate>("UnityEngine.Jobs.TransformAccess::SetLocalScale");
			TransformAccess.GetWorldToLocalMatrixDelegateField = IL2CPP.ResolveICall<TransformAccess.GetWorldToLocalMatrixDelegate>("UnityEngine.Jobs.TransformAccess::GetWorldToLocalMatrix");
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x00073720 File Offset: 0x00071920
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TransformAccess>.NativeClassPtr, ref this));
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x0007374C File Offset: 0x0007194C
		// (set) Token: 0x06002426 RID: 9254 RVA: 0x00073768 File Offset: 0x00071968
		public Vector3 localPosition
		{
			get
			{
				Vector3 vector;
				TransformAccess.GetLocalPosition(ref this, out vector);
				return vector;
			}
			set
			{
				TransformAccess.SetLocalPosition(ref this, ref value);
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x00073774 File Offset: 0x00071974
		// (set) Token: 0x06002428 RID: 9256 RVA: 0x00073790 File Offset: 0x00071990
		public Quaternion localRotation
		{
			get
			{
				Quaternion quaternion;
				TransformAccess.GetLocalRotation(ref this, out quaternion);
				return quaternion;
			}
			set
			{
				TransformAccess.SetLocalRotation(ref this, ref value);
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x0600242A RID: 9258 RVA: 0x000737A8 File Offset: 0x000719A8
		public Matrix4x4 worldToLocalMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				TransformAccess.GetWorldToLocalMatrix(ref this, out matrix4x);
				return matrix4x;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x000737C4 File Offset: 0x000719C4
		public bool isValid
		{
			get
			{
				return this.hierarchy != IntPtr.Zero;
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x000737D6 File Offset: 0x000719D6
		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			TransformAccess.SetPositionAndRotation_Internal(ref this, ref position, ref rotation);
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000737E4 File Offset: 0x000719E4
		public void SetLocalPositionAndRotation(Vector3 localPosition, Quaternion localRotation)
		{
			TransformAccess.SetLocalPositionAndRotation_Internal(ref this, ref localPosition, ref localRotation);
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x000737F2 File Offset: 0x000719F2
		public void GetPositionAndRotation(out Vector3 position, out Quaternion rotation)
		{
			TransformAccess.GetPositionAndRotation_Internal(ref this, out position, out rotation);
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x000737FE File Offset: 0x000719FE
		public void GetLocalPositionAndRotation(out Vector3 localPosition, out Quaternion localRotation)
		{
			TransformAccess.GetLocalPositionAndRotation_Internal(ref this, out localPosition, out localRotation);
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x0007380A File Offset: 0x00071A0A
		public static void SetPositionAndRotation_Internal(ref TransformAccess access, ref Vector3 position, ref Quaternion rotation)
		{
			TransformAccess.SetPositionAndRotation_InternalDelegateField(ref access, ref position, ref rotation);
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x00073822 File Offset: 0x00071A22
		public static void SetLocalPositionAndRotation_Internal(ref TransformAccess access, ref Vector3 localPosition, ref Quaternion localRotation)
		{
			TransformAccess.SetLocalPositionAndRotation_InternalDelegateField(ref access, ref localPosition, ref localRotation);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x0007383A File Offset: 0x00071A3A
		public static void GetPositionAndRotation_Internal(ref TransformAccess access, out Vector3 position, out Quaternion rotation)
		{
			TransformAccess.GetPositionAndRotation_InternalDelegateField(ref access, out position, out rotation);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x00073852 File Offset: 0x00071A52
		public static void GetLocalPositionAndRotation_Internal(ref TransformAccess access, out Vector3 localPosition, out Quaternion localRotation)
		{
			TransformAccess.GetLocalPositionAndRotation_InternalDelegateField(ref access, out localPosition, out localRotation);
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x0007386A File Offset: 0x00071A6A
		public static void SetPosition(ref TransformAccess access, ref Vector3 p)
		{
			TransformAccess.SetPositionDelegateField(ref access, ref p);
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x0007387E File Offset: 0x00071A7E
		public static void SetRotation(ref TransformAccess access, ref Quaternion r)
		{
			TransformAccess.SetRotationDelegateField(ref access, ref r);
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00073892 File Offset: 0x00071A92
		public static void GetLocalPosition(ref TransformAccess access, out Vector3 p)
		{
			TransformAccess.GetLocalPositionDelegateField(ref access, out p);
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x000738A6 File Offset: 0x00071AA6
		public static void SetLocalPosition(ref TransformAccess access, ref Vector3 p)
		{
			TransformAccess.SetLocalPositionDelegateField(ref access, ref p);
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000738BA File Offset: 0x00071ABA
		public static void GetLocalRotation(ref TransformAccess access, out Quaternion r)
		{
			TransformAccess.GetLocalRotationDelegateField(ref access, out r);
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x000738CE File Offset: 0x00071ACE
		public static void SetLocalRotation(ref TransformAccess access, ref Quaternion r)
		{
			TransformAccess.SetLocalRotationDelegateField(ref access, ref r);
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x000738E2 File Offset: 0x00071AE2
		public static void SetLocalScale(ref TransformAccess access, ref Vector3 r)
		{
			TransformAccess.SetLocalScaleDelegateField(ref access, ref r);
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000738F6 File Offset: 0x00071AF6
		public static void GetWorldToLocalMatrix(ref TransformAccess access, out Matrix4x4 m)
		{
			TransformAccess.GetWorldToLocalMatrixDelegateField(ref access, out m);
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x0007390C File Offset: 0x00071B0C
		public void CheckHierarchyValid()
		{
			bool flag = !this.isValid;
			if (flag)
			{
				throw new NullReferenceException("The TransformAccess is not valid and points to an invalid hierarchy");
			}
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x0000854F File Offset: 0x0000674F
		public void MarkReadWrite()
		{
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x0000854F File Offset: 0x0000674F
		public void MarkReadOnly()
		{
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x0000854F File Offset: 0x0000674F
		public void CheckWriteAccess()
		{
		}

		// Token: 0x04001622 RID: 5666
		private static readonly IntPtr NativeFieldInfoPtr_hierarchy;

		// Token: 0x04001623 RID: 5667
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04001624 RID: 5668
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_get_Vector3_0;

		// Token: 0x04001625 RID: 5669
		private static readonly IntPtr NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0;

		// Token: 0x04001626 RID: 5670
		private static readonly IntPtr NativeMethodInfoPtr_get_localScale_Public_get_Vector3_0;

		// Token: 0x04001627 RID: 5671
		private static readonly IntPtr NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0;

		// Token: 0x04001628 RID: 5672
		private static readonly IntPtr NativeMethodInfoPtr_GetPosition_Private_Static_Void_byref_TransformAccess_byref_Vector3_0;

		// Token: 0x04001629 RID: 5673
		private static readonly IntPtr NativeMethodInfoPtr_GetRotation_Private_Static_Void_byref_TransformAccess_byref_Quaternion_0;

		// Token: 0x0400162A RID: 5674
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalScale_Private_Static_Void_byref_TransformAccess_byref_Vector3_0;

		// Token: 0x0400162B RID: 5675
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalToWorldMatrix_Private_Static_Void_byref_TransformAccess_byref_Matrix4x4_0;

		// Token: 0x0400162C RID: 5676
		[FieldOffset(0)]
		public IntPtr hierarchy;

		// Token: 0x0400162D RID: 5677
		[FieldOffset(8)]
		public int index;

		// Token: 0x0400162E RID: 5678
		private static readonly TransformAccess.SetPositionAndRotation_InternalDelegate SetPositionAndRotation_InternalDelegateField;

		// Token: 0x0400162F RID: 5679
		private static readonly TransformAccess.SetLocalPositionAndRotation_InternalDelegate SetLocalPositionAndRotation_InternalDelegateField;

		// Token: 0x04001630 RID: 5680
		private static readonly TransformAccess.GetPositionAndRotation_InternalDelegate GetPositionAndRotation_InternalDelegateField;

		// Token: 0x04001631 RID: 5681
		private static readonly TransformAccess.GetLocalPositionAndRotation_InternalDelegate GetLocalPositionAndRotation_InternalDelegateField;

		// Token: 0x04001632 RID: 5682
		private static readonly TransformAccess.SetPositionDelegate SetPositionDelegateField;

		// Token: 0x04001633 RID: 5683
		private static readonly TransformAccess.SetRotationDelegate SetRotationDelegateField;

		// Token: 0x04001634 RID: 5684
		private static readonly TransformAccess.GetLocalPositionDelegate GetLocalPositionDelegateField;

		// Token: 0x04001635 RID: 5685
		private static readonly TransformAccess.SetLocalPositionDelegate SetLocalPositionDelegateField;

		// Token: 0x04001636 RID: 5686
		private static readonly TransformAccess.GetLocalRotationDelegate GetLocalRotationDelegateField;

		// Token: 0x04001637 RID: 5687
		private static readonly TransformAccess.SetLocalRotationDelegate SetLocalRotationDelegateField;

		// Token: 0x04001638 RID: 5688
		private static readonly TransformAccess.SetLocalScaleDelegate SetLocalScaleDelegateField;

		// Token: 0x04001639 RID: 5689
		private static readonly TransformAccess.GetWorldToLocalMatrixDelegate GetWorldToLocalMatrixDelegateField;

		// Token: 0x020006C3 RID: 1731
		// (Invoke) Token: 0x06002441 RID: 9281
		private delegate void SetPositionAndRotation_InternalDelegate(IntPtr access, IntPtr position, IntPtr rotation);

		// Token: 0x020006C4 RID: 1732
		// (Invoke) Token: 0x06002443 RID: 9283
		private delegate void SetLocalPositionAndRotation_InternalDelegate(IntPtr access, IntPtr localPosition, IntPtr localRotation);

		// Token: 0x020006C5 RID: 1733
		// (Invoke) Token: 0x06002445 RID: 9285
		private delegate void GetPositionAndRotation_InternalDelegate(IntPtr access, [Out] IntPtr position, [Out] IntPtr rotation);

		// Token: 0x020006C6 RID: 1734
		// (Invoke) Token: 0x06002447 RID: 9287
		private delegate void GetLocalPositionAndRotation_InternalDelegate(IntPtr access, [Out] IntPtr localPosition, [Out] IntPtr localRotation);

		// Token: 0x020006C7 RID: 1735
		// (Invoke) Token: 0x06002449 RID: 9289
		private delegate void SetPositionDelegate(IntPtr access, IntPtr p);

		// Token: 0x020006C8 RID: 1736
		// (Invoke) Token: 0x0600244B RID: 9291
		private delegate void SetRotationDelegate(IntPtr access, IntPtr r);

		// Token: 0x020006C9 RID: 1737
		// (Invoke) Token: 0x0600244D RID: 9293
		private delegate void GetLocalPositionDelegate(IntPtr access, [Out] IntPtr p);

		// Token: 0x020006CA RID: 1738
		// (Invoke) Token: 0x0600244F RID: 9295
		private delegate void SetLocalPositionDelegate(IntPtr access, IntPtr p);

		// Token: 0x020006CB RID: 1739
		// (Invoke) Token: 0x06002451 RID: 9297
		private delegate void GetLocalRotationDelegate(IntPtr access, [Out] IntPtr r);

		// Token: 0x020006CC RID: 1740
		// (Invoke) Token: 0x06002453 RID: 9299
		private delegate void SetLocalRotationDelegate(IntPtr access, IntPtr r);

		// Token: 0x020006CD RID: 1741
		// (Invoke) Token: 0x06002455 RID: 9301
		private delegate void SetLocalScaleDelegate(IntPtr access, IntPtr r);

		// Token: 0x020006CE RID: 1742
		// (Invoke) Token: 0x06002457 RID: 9303
		private delegate void GetWorldToLocalMatrixDelegate(IntPtr access, [Out] IntPtr m);
	}
}
