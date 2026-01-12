using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace UnityEngine
{
	// Token: 0x02000644 RID: 1604
	public class Transform : Component
	{
		// Token: 0x0600215A RID: 8538 RVA: 0x0006B2D8 File Offset: 0x000694D8
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Transform()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Transform>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x0006B324 File Offset: 0x00069524
		// (set) Token: 0x0600215C RID: 8540 RVA: 0x0006B374 File Offset: 0x00069574
		public unsafe Vector3 position
		{
			[CallerCount(478)]
			[CachedScanResults(RefRangeStart = 829509, RefRangeEnd = 829987, XrefRangeStart = 829507, XrefRangeEnd = 829509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_position_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(216)]
			[CachedScanResults(RefRangeStart = 829989, RefRangeEnd = 830205, XrefRangeStart = 829987, XrefRangeEnd = 829989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0006B3C8 File Offset: 0x000695C8
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x0006B418 File Offset: 0x00069618
		public unsafe Vector3 localPosition
		{
			[CallerCount(428)]
			[CachedScanResults(RefRangeStart = 830207, RefRangeEnd = 830635, XrefRangeStart = 830205, XrefRangeEnd = 830207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localPosition_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(390)]
			[CachedScanResults(RefRangeStart = 830637, RefRangeEnd = 831027, XrefRangeStart = 830635, XrefRangeEnd = 830637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_localPosition_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x0006B46C File Offset: 0x0006966C
		// (set) Token: 0x06002160 RID: 8544 RVA: 0x0006B4BC File Offset: 0x000696BC
		public unsafe Vector3 eulerAngles
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 831031, RefRangeEnd = 831033, XrefRangeStart = 831027, XrefRangeEnd = 831031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_eulerAngles_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 831036, RefRangeEnd = 831038, XrefRangeStart = 831033, XrefRangeEnd = 831036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_eulerAngles_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x0006B510 File Offset: 0x00069710
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x0006B560 File Offset: 0x00069760
		public unsafe Vector3 localEulerAngles
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 831042, RefRangeEnd = 831045, XrefRangeStart = 831038, XrefRangeEnd = 831042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localEulerAngles_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 831048, RefRangeEnd = 831055, XrefRangeStart = 831045, XrefRangeEnd = 831048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_localEulerAngles_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x0006B5B4 File Offset: 0x000697B4
		// (set) Token: 0x060021A7 RID: 8615 RVA: 0x0006D41C File Offset: 0x0006B61C
		public unsafe Vector3 right
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 831060, RefRangeEnd = 831069, XrefRangeStart = 831055, XrefRangeEnd = 831060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_right_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.rotation = Quaternion.FromToRotation(Vector3.right, value);
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x0006B604 File Offset: 0x00069804
		// (set) Token: 0x060021A8 RID: 8616 RVA: 0x0006D431 File Offset: 0x0006B631
		public unsafe Vector3 up
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 831074, RefRangeEnd = 831082, XrefRangeStart = 831069, XrefRangeEnd = 831074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_up_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.rotation = Quaternion.FromToRotation(Vector3.up, value);
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x0006B654 File Offset: 0x00069854
		// (set) Token: 0x060021A9 RID: 8617 RVA: 0x0006D446 File Offset: 0x0006B646
		public unsafe Vector3 forward
		{
			[CallerCount(38)]
			[CachedScanResults(RefRangeStart = 831087, RefRangeEnd = 831125, XrefRangeStart = 831082, XrefRangeEnd = 831087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_forward_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.rotation = Quaternion.LookRotation(value);
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x0006B6A4 File Offset: 0x000698A4
		// (set) Token: 0x06002167 RID: 8551 RVA: 0x0006B6F4 File Offset: 0x000698F4
		public unsafe Quaternion rotation
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 831127, RefRangeEnd = 831344, XrefRangeStart = 831125, XrefRangeEnd = 831127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(252)]
			[CachedScanResults(RefRangeStart = 831346, RefRangeEnd = 831598, XrefRangeStart = 831344, XrefRangeEnd = 831346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x0006B748 File Offset: 0x00069948
		// (set) Token: 0x06002169 RID: 8553 RVA: 0x0006B798 File Offset: 0x00069998
		public unsafe Quaternion localRotation
		{
			[CallerCount(117)]
			[CachedScanResults(RefRangeStart = 831600, RefRangeEnd = 831717, XrefRangeStart = 831598, XrefRangeEnd = 831600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localRotation_Public_get_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 831719, RefRangeEnd = 831747, XrefRangeStart = 831717, XrefRangeEnd = 831719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_localRotation_Public_set_Void_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x0006B7EC File Offset: 0x000699EC
		// (set) Token: 0x0600216B RID: 8555 RVA: 0x0006B83C File Offset: 0x00069A3C
		public unsafe Vector3 localScale
		{
			[CallerCount(249)]
			[CachedScanResults(RefRangeStart = 831749, RefRangeEnd = 831998, XrefRangeStart = 831747, XrefRangeEnd = 831749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localScale_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(535)]
			[CachedScanResults(RefRangeStart = 832000, RefRangeEnd = 832535, XrefRangeStart = 831998, XrefRangeEnd = 832000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_localScale_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x0006B890 File Offset: 0x00069A90
		// (set) Token: 0x0600216D RID: 8557 RVA: 0x0006B8E8 File Offset: 0x00069AE8
		public unsafe Transform parent
		{
			[CallerCount(847)]
			[CachedScanResults(RefRangeStart = 832537, RefRangeEnd = 833384, XrefRangeStart = 832535, XrefRangeEnd = 832537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_parent_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
			[CallerCount(228)]
			[CachedScanResults(RefRangeStart = 833394, RefRangeEnd = 833622, XrefRangeStart = 833384, XrefRangeEnd = 833394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_parent_Public_set_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x0006B944 File Offset: 0x00069B44
		// (set) Token: 0x0600216F RID: 8559 RVA: 0x0006B99C File Offset: 0x00069B9C
		public unsafe Transform parentInternal
		{
			[CallerCount(847)]
			[CachedScanResults(RefRangeStart = 832537, RefRangeEnd = 833384, XrefRangeStart = 832537, XrefRangeEnd = 833384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_parentInternal_Internal_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
			[CallerCount(149)]
			[CachedScanResults(RefRangeStart = 833624, RefRangeEnd = 833773, XrefRangeStart = 833622, XrefRangeEnd = 833624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_parentInternal_Internal_set_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0006B9F8 File Offset: 0x00069BF8
		[CallerCount(847)]
		[CachedScanResults(RefRangeStart = 832537, RefRangeEnd = 833384, XrefRangeStart = 832537, XrefRangeEnd = 833384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Transform GetParent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_GetParent_Private_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0006BA50 File Offset: 0x00069C50
		[CallerCount(149)]
		[CachedScanResults(RefRangeStart = 833624, RefRangeEnd = 833773, XrefRangeStart = 833624, XrefRangeEnd = 833773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParent(Transform p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_SetParent_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x0006BAAC File Offset: 0x00069CAC
		[CallerCount(292)]
		[CachedScanResults(RefRangeStart = 833775, RefRangeEnd = 834067, XrefRangeStart = 833773, XrefRangeEnd = 833775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParent(Transform parent, bool worldPositionStays)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldPositionStays;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_SetParent_Public_Void_Transform_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06002173 RID: 8563 RVA: 0x0006BB18 File Offset: 0x00069D18
		public unsafe Matrix4x4 worldToLocalMatrix
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 834069, RefRangeEnd = 834075, XrefRangeStart = 834067, XrefRangeEnd = 834069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_worldToLocalMatrix_Public_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x0006BB68 File Offset: 0x00069D68
		public unsafe Matrix4x4 localToWorldMatrix
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 834077, RefRangeEnd = 834086, XrefRangeStart = 834075, XrefRangeEnd = 834077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x0006BBB8 File Offset: 0x00069DB8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 834095, RefRangeEnd = 834099, XrefRangeStart = 834086, XrefRangeEnd = 834095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Translate(Vector3 translation, Space relativeTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref translation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relativeTo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_Translate_Public_Void_Vector3_Space_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x0006BC20 File Offset: 0x00069E20
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 834105, RefRangeEnd = 834143, XrefRangeStart = 834099, XrefRangeEnd = 834105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Translate(float x, float y, float z)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_Translate_Public_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x0006BC9C File Offset: 0x00069E9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 834158, RefRangeEnd = 834161, XrefRangeStart = 834143, XrefRangeEnd = 834158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rotate(Vector3 eulers, Space relativeTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eulers;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relativeTo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_Rotate_Public_Void_Vector3_Space_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x0006BD04 File Offset: 0x00069F04
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 834162, RefRangeEnd = 834204, XrefRangeStart = 834161, XrefRangeEnd = 834162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rotate(Vector3 eulers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eulers;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_Rotate_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x0006BD58 File Offset: 0x00069F58
		[CallerCount(41)]
		[CachedScanResults(RefRangeStart = 834205, RefRangeEnd = 834246, XrefRangeStart = 834204, XrefRangeEnd = 834205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rotate(float xAngle, float yAngle, float zAngle, Space relativeTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xAngle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yAngle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zAngle;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relativeTo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_Rotate_Public_Void_Single_Single_Single_Space_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x0006BDE8 File Offset: 0x00069FE8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 834247, RefRangeEnd = 834260, XrefRangeStart = 834246, XrefRangeEnd = 834247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rotate(float xAngle, float yAngle, float zAngle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xAngle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yAngle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zAngle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_Rotate_Public_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x0006BE64 File Offset: 0x0006A064
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 834262, RefRangeEnd = 834264, XrefRangeStart = 834260, XrefRangeEnd = 834262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 TransformDirection(Vector3 direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref direction;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_TransformDirection_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x0006BEC8 File Offset: 0x0006A0C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 834266, RefRangeEnd = 834267, XrefRangeStart = 834264, XrefRangeEnd = 834266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 InverseTransformDirection(Vector3 direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref direction;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_InverseTransformDirection_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x0006BF2C File Offset: 0x0006A12C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 834269, RefRangeEnd = 834271, XrefRangeStart = 834267, XrefRangeEnd = 834269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 TransformVector(Vector3 vector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vector;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_TransformVector_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x0006BF90 File Offset: 0x0006A190
		[CallerCount(74)]
		[CachedScanResults(RefRangeStart = 834273, RefRangeEnd = 834347, XrefRangeStart = 834271, XrefRangeEnd = 834273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 TransformPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_TransformPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x0006BFF4 File Offset: 0x0006A1F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 834349, RefRangeEnd = 834353, XrefRangeStart = 834347, XrefRangeEnd = 834349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 TransformPoint(float x, float y, float z)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_TransformPoint_Public_Vector3_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x0006C07C File Offset: 0x0006A27C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 834355, RefRangeEnd = 834368, XrefRangeStart = 834353, XrefRangeEnd = 834355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 InverseTransformPoint(Vector3 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_InverseTransformPoint_Public_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x0006C0E0 File Offset: 0x0006A2E0
		public unsafe Transform root
		{
			[CallerCount(46)]
			[CachedScanResults(RefRangeStart = 834370, RefRangeEnd = 834416, XrefRangeStart = 834368, XrefRangeEnd = 834370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_root_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x0006C138 File Offset: 0x0006A338
		[CallerCount(46)]
		[CachedScanResults(RefRangeStart = 834370, RefRangeEnd = 834416, XrefRangeStart = 834370, XrefRangeEnd = 834416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Transform GetRoot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_GetRoot_Private_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x0006C190 File Offset: 0x0006A390
		public unsafe int childCount
		{
			[CallerCount(189)]
			[CachedScanResults(RefRangeStart = 834418, RefRangeEnd = 834607, XrefRangeStart = 834416, XrefRangeEnd = 834418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_childCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x0006C1E0 File Offset: 0x0006A3E0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 834609, RefRangeEnd = 834617, XrefRangeStart = 834607, XrefRangeEnd = 834609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAsFirstSibling()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_SetAsFirstSibling_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x0006C224 File Offset: 0x0006A424
		[CallerCount(114)]
		[CachedScanResults(RefRangeStart = 834619, RefRangeEnd = 834733, XrefRangeStart = 834617, XrefRangeEnd = 834619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAsLastSibling()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_SetAsLastSibling_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x0006C268 File Offset: 0x0006A468
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 834735, RefRangeEnd = 834848, XrefRangeStart = 834733, XrefRangeEnd = 834735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSiblingIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_SetSiblingIndex_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x0006C2BC File Offset: 0x0006A4BC
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 834850, RefRangeEnd = 834921, XrefRangeStart = 834848, XrefRangeEnd = 834850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSiblingIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_GetSiblingIndex_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x0006C30C File Offset: 0x0006A50C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 834921, XrefRangeEnd = 834923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform FindRelativeTransformWithPath(Transform transform, string path, bool isActiveOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isActiveOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_FindRelativeTransformWithPath_Private_Static_Transform_Transform_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x0006C398 File Offset: 0x0006A598
		[CallerCount(54)]
		[CachedScanResults(RefRangeStart = 834932, RefRangeEnd = 834986, XrefRangeStart = 834923, XrefRangeEnd = 834932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Transform Find(string n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_Find_Public_Transform_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x0006C408 File Offset: 0x0006A608
		public unsafe Vector3 lossyScale
		{
			[CallerCount(65)]
			[CachedScanResults(RefRangeStart = 834988, RefRangeEnd = 835053, XrefRangeStart = 834986, XrefRangeEnd = 834988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_lossyScale_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x0006C458 File Offset: 0x0006A658
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 835055, RefRangeEnd = 835060, XrefRangeStart = 835053, XrefRangeEnd = 835055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsChildOf(Transform parent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_IsChildOf_Public_Boolean_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x0600218C RID: 8588 RVA: 0x0006C4C0 File Offset: 0x0006A6C0
		// (set) Token: 0x0600218D RID: 8589 RVA: 0x0006C510 File Offset: 0x0006A710
		public unsafe bool hasChanged
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 835062, RefRangeEnd = 835064, XrefRangeStart = 835060, XrefRangeEnd = 835062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_hasChanged_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 835066, RefRangeEnd = 835067, XrefRangeStart = 835064, XrefRangeEnd = 835066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_hasChanged_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x0006C564 File Offset: 0x0006A764
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 835072, RefRangeEnd = 835127, XrefRangeStart = 835067, XrefRangeEnd = 835072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x0006C5BC File Offset: 0x0006A7BC
		[CallerCount(824)]
		[CachedScanResults(RefRangeStart = 835129, RefRangeEnd = 835953, XrefRangeStart = 835127, XrefRangeEnd = 835129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Transform GetChild(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_GetChild_Public_Transform_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x0006C624 File Offset: 0x0006A824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835953, XrefRangeEnd = 835955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_position_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_position_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x0006C67C File Offset: 0x0006A87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835955, XrefRangeEnd = 835957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_position_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_position_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x0006C6D4 File Offset: 0x0006A8D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835957, XrefRangeEnd = 835959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_localPosition_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localPosition_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x0006C72C File Offset: 0x0006A92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835959, XrefRangeEnd = 835961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_localPosition_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_localPosition_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x0006C784 File Offset: 0x0006A984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835961, XrefRangeEnd = 835963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_rotation_Injected(out Quaternion ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_rotation_Injected_Private_Void_byref_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x0006C7DC File Offset: 0x0006A9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835963, XrefRangeEnd = 835965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_rotation_Injected(ref Quaternion value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_rotation_Injected_Private_Void_byref_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x0006C834 File Offset: 0x0006AA34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835965, XrefRangeEnd = 835967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_localRotation_Injected(out Quaternion ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localRotation_Injected_Private_Void_byref_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x0006C88C File Offset: 0x0006AA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835967, XrefRangeEnd = 835969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_localRotation_Injected(ref Quaternion value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_localRotation_Injected_Private_Void_byref_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x0006C8E4 File Offset: 0x0006AAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835969, XrefRangeEnd = 835971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_localScale_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localScale_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x0006C93C File Offset: 0x0006AB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835971, XrefRangeEnd = 835973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_localScale_Injected(ref Vector3 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_set_localScale_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x0006C994 File Offset: 0x0006AB94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835973, XrefRangeEnd = 835975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_worldToLocalMatrix_Injected(out Matrix4x4 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_worldToLocalMatrix_Injected_Private_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x0006C9EC File Offset: 0x0006ABEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835975, XrefRangeEnd = 835977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_localToWorldMatrix_Injected(out Matrix4x4 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_localToWorldMatrix_Injected_Private_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x0006CA44 File Offset: 0x0006AC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835977, XrefRangeEnd = 835979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &direction;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_TransformDirection_Injected_Private_Void_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x0006CAB0 File Offset: 0x0006ACB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835979, XrefRangeEnd = 835981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InverseTransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &direction;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_InverseTransformDirection_Injected_Private_Void_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x0006CB1C File Offset: 0x0006AD1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835981, XrefRangeEnd = 835983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TransformVector_Injected(ref Vector3 vector, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &vector;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_TransformVector_Injected_Private_Void_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x0006CB88 File Offset: 0x0006AD88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835983, XrefRangeEnd = 835985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TransformPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_TransformPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x0006CBF4 File Offset: 0x0006ADF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835985, XrefRangeEnd = 835987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_InverseTransformPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x0006CC60 File Offset: 0x0006AE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835987, XrefRangeEnd = 835989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_lossyScale_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.NativeMethodInfoPtr_get_lossyScale_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x0006CCB8 File Offset: 0x0006AEB8
		// Note: this type is marked as 'beforefieldinit'.
		static Transform()
		{
			Il2CppClassPointerStore<Transform>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Transform");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Transform>.NativeClassPtr);
			Transform.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665802);
			Transform.NativeMethodInfoPtr_get_position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665803);
			Transform.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665804);
			Transform.NativeMethodInfoPtr_get_localPosition_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665805);
			Transform.NativeMethodInfoPtr_set_localPosition_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665806);
			Transform.NativeMethodInfoPtr_get_eulerAngles_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665807);
			Transform.NativeMethodInfoPtr_set_eulerAngles_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665808);
			Transform.NativeMethodInfoPtr_get_localEulerAngles_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665809);
			Transform.NativeMethodInfoPtr_set_localEulerAngles_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665810);
			Transform.NativeMethodInfoPtr_get_right_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665811);
			Transform.NativeMethodInfoPtr_get_up_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665812);
			Transform.NativeMethodInfoPtr_get_forward_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665813);
			Transform.NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665814);
			Transform.NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665815);
			Transform.NativeMethodInfoPtr_get_localRotation_Public_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665816);
			Transform.NativeMethodInfoPtr_set_localRotation_Public_set_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665817);
			Transform.NativeMethodInfoPtr_get_localScale_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665818);
			Transform.NativeMethodInfoPtr_set_localScale_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665819);
			Transform.NativeMethodInfoPtr_get_parent_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665820);
			Transform.NativeMethodInfoPtr_set_parent_Public_set_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665821);
			Transform.NativeMethodInfoPtr_get_parentInternal_Internal_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665822);
			Transform.NativeMethodInfoPtr_set_parentInternal_Internal_set_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665823);
			Transform.NativeMethodInfoPtr_GetParent_Private_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665824);
			Transform.NativeMethodInfoPtr_SetParent_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665825);
			Transform.NativeMethodInfoPtr_SetParent_Public_Void_Transform_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665826);
			Transform.NativeMethodInfoPtr_get_worldToLocalMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665827);
			Transform.NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665828);
			Transform.NativeMethodInfoPtr_Translate_Public_Void_Vector3_Space_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665829);
			Transform.NativeMethodInfoPtr_Translate_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665830);
			Transform.NativeMethodInfoPtr_Rotate_Public_Void_Vector3_Space_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665831);
			Transform.NativeMethodInfoPtr_Rotate_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665832);
			Transform.NativeMethodInfoPtr_Rotate_Public_Void_Single_Single_Single_Space_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665833);
			Transform.NativeMethodInfoPtr_Rotate_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665834);
			Transform.NativeMethodInfoPtr_TransformDirection_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665835);
			Transform.NativeMethodInfoPtr_InverseTransformDirection_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665836);
			Transform.NativeMethodInfoPtr_TransformVector_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665837);
			Transform.NativeMethodInfoPtr_TransformPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665838);
			Transform.NativeMethodInfoPtr_TransformPoint_Public_Vector3_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665839);
			Transform.NativeMethodInfoPtr_InverseTransformPoint_Public_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665840);
			Transform.NativeMethodInfoPtr_get_root_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665841);
			Transform.NativeMethodInfoPtr_GetRoot_Private_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665842);
			Transform.NativeMethodInfoPtr_get_childCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665843);
			Transform.NativeMethodInfoPtr_SetAsFirstSibling_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665844);
			Transform.NativeMethodInfoPtr_SetAsLastSibling_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665845);
			Transform.NativeMethodInfoPtr_SetSiblingIndex_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665846);
			Transform.NativeMethodInfoPtr_GetSiblingIndex_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665847);
			Transform.NativeMethodInfoPtr_FindRelativeTransformWithPath_Private_Static_Transform_Transform_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665848);
			Transform.NativeMethodInfoPtr_Find_Public_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665849);
			Transform.NativeMethodInfoPtr_get_lossyScale_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665850);
			Transform.NativeMethodInfoPtr_IsChildOf_Public_Boolean_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665851);
			Transform.NativeMethodInfoPtr_get_hasChanged_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665852);
			Transform.NativeMethodInfoPtr_set_hasChanged_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665853);
			Transform.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665854);
			Transform.NativeMethodInfoPtr_GetChild_Public_Transform_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665855);
			Transform.NativeMethodInfoPtr_get_position_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665856);
			Transform.NativeMethodInfoPtr_set_position_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665857);
			Transform.NativeMethodInfoPtr_get_localPosition_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665858);
			Transform.NativeMethodInfoPtr_set_localPosition_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665859);
			Transform.NativeMethodInfoPtr_get_rotation_Injected_Private_Void_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665860);
			Transform.NativeMethodInfoPtr_set_rotation_Injected_Private_Void_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665861);
			Transform.NativeMethodInfoPtr_get_localRotation_Injected_Private_Void_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665862);
			Transform.NativeMethodInfoPtr_set_localRotation_Injected_Private_Void_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665863);
			Transform.NativeMethodInfoPtr_get_localScale_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665864);
			Transform.NativeMethodInfoPtr_set_localScale_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665865);
			Transform.NativeMethodInfoPtr_get_worldToLocalMatrix_Injected_Private_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665866);
			Transform.NativeMethodInfoPtr_get_localToWorldMatrix_Injected_Private_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665867);
			Transform.NativeMethodInfoPtr_TransformDirection_Injected_Private_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665868);
			Transform.NativeMethodInfoPtr_InverseTransformDirection_Injected_Private_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665869);
			Transform.NativeMethodInfoPtr_TransformVector_Injected_Private_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665870);
			Transform.NativeMethodInfoPtr_TransformPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665871);
			Transform.NativeMethodInfoPtr_InverseTransformPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665872);
			Transform.NativeMethodInfoPtr_get_lossyScale_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform>.NativeClassPtr, 100665873);
			Transform.GetRotationOrderInternalDelegateField = IL2CPP.ResolveICall<Transform.GetRotationOrderInternalDelegate>("UnityEngine.Transform::GetRotationOrderInternal");
			Transform.SetRotationOrderInternalDelegateField = IL2CPP.ResolveICall<Transform.SetRotationOrderInternalDelegate>("UnityEngine.Transform::SetRotationOrderInternal");
			Transform.GetPositionAndRotationDelegateField = IL2CPP.ResolveICall<Transform.GetPositionAndRotationDelegate>("UnityEngine.Transform::GetPositionAndRotation");
			Transform.GetLocalPositionAndRotationDelegateField = IL2CPP.ResolveICall<Transform.GetLocalPositionAndRotationDelegate>("UnityEngine.Transform::GetLocalPositionAndRotation");
			Transform.DetachChildrenDelegateField = IL2CPP.ResolveICall<Transform.DetachChildrenDelegate>("UnityEngine.Transform::DetachChildren");
			Transform.MoveAfterSiblingDelegateField = IL2CPP.ResolveICall<Transform.MoveAfterSiblingDelegate>("UnityEngine.Transform::MoveAfterSibling");
			Transform.SendTransformChangedScaleDelegateField = IL2CPP.ResolveICall<Transform.SendTransformChangedScaleDelegate>("UnityEngine.Transform::SendTransformChangedScale");
			Transform.GetChildCountDelegateField = IL2CPP.ResolveICall<Transform.GetChildCountDelegate>("UnityEngine.Transform::GetChildCount");
			Transform.internal_getHierarchyCapacityDelegateField = IL2CPP.ResolveICall<Transform.internal_getHierarchyCapacityDelegate>("UnityEngine.Transform::internal_getHierarchyCapacity");
			Transform.internal_setHierarchyCapacityDelegateField = IL2CPP.ResolveICall<Transform.internal_setHierarchyCapacityDelegate>("UnityEngine.Transform::internal_setHierarchyCapacity");
			Transform.internal_getHierarchyCountDelegateField = IL2CPP.ResolveICall<Transform.internal_getHierarchyCountDelegate>("UnityEngine.Transform::internal_getHierarchyCount");
			Transform.IsNonUniformScaleTransformDelegateField = IL2CPP.ResolveICall<Transform.IsNonUniformScaleTransformDelegate>("UnityEngine.Transform::IsNonUniformScaleTransform");
			Transform.SetConstrainProportionsScaleDelegateField = IL2CPP.ResolveICall<Transform.SetConstrainProportionsScaleDelegate>("UnityEngine.Transform::SetConstrainProportionsScale");
			Transform.IsConstrainProportionsScaleDelegateField = IL2CPP.ResolveICall<Transform.IsConstrainProportionsScaleDelegate>("UnityEngine.Transform::IsConstrainProportionsScale");
			Transform.GetLocalEulerAngles_InjectedDelegateField = IL2CPP.ResolveICall<Transform.GetLocalEulerAngles_InjectedDelegate>("UnityEngine.Transform::GetLocalEulerAngles_Injected");
			Transform.SetLocalEulerAngles_InjectedDelegateField = IL2CPP.ResolveICall<Transform.SetLocalEulerAngles_InjectedDelegate>("UnityEngine.Transform::SetLocalEulerAngles_Injected");
			Transform.SetLocalEulerHint_InjectedDelegateField = IL2CPP.ResolveICall<Transform.SetLocalEulerHint_InjectedDelegate>("UnityEngine.Transform::SetLocalEulerHint_Injected");
			Transform.SetPositionAndRotation_InjectedDelegateField = IL2CPP.ResolveICall<Transform.SetPositionAndRotation_InjectedDelegate>("UnityEngine.Transform::SetPositionAndRotation_Injected");
			Transform.SetLocalPositionAndRotation_InjectedDelegateField = IL2CPP.ResolveICall<Transform.SetLocalPositionAndRotation_InjectedDelegate>("UnityEngine.Transform::SetLocalPositionAndRotation_Injected");
			Transform.RotateAroundInternal_InjectedDelegateField = IL2CPP.ResolveICall<Transform.RotateAroundInternal_InjectedDelegate>("UnityEngine.Transform::RotateAroundInternal_Injected");
			Transform.Internal_LookAt_InjectedDelegateField = IL2CPP.ResolveICall<Transform.Internal_LookAt_InjectedDelegate>("UnityEngine.Transform::Internal_LookAt_Injected");
			Transform.InverseTransformVector_InjectedDelegateField = IL2CPP.ResolveICall<Transform.InverseTransformVector_InjectedDelegate>("UnityEngine.Transform::InverseTransformVector_Injected");
			Transform.RotateAround_InjectedDelegateField = IL2CPP.ResolveICall<Transform.RotateAround_InjectedDelegate>("UnityEngine.Transform::RotateAround_Injected");
			Transform.RotateAroundLocal_InjectedDelegateField = IL2CPP.ResolveICall<Transform.RotateAroundLocal_InjectedDelegate>("UnityEngine.Transform::RotateAroundLocal_Injected");
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x0002828F File Offset: 0x0002648F
		public Transform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x0006D3F0 File Offset: 0x0006B5F0
		public Vector3 GetLocalEulerAngles(RotationOrder order)
		{
			Vector3 vector;
			this.GetLocalEulerAngles_Injected(order, out vector);
			return vector;
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x0006D407 File Offset: 0x0006B607
		public void SetLocalEulerAngles(Vector3 euler, RotationOrder order)
		{
			this.SetLocalEulerAngles_Injected(ref euler, order);
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x0006D412 File Offset: 0x0006B612
		public void SetLocalEulerHint(Vector3 euler)
		{
			this.SetLocalEulerHint_Injected(ref euler);
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x0006D458 File Offset: 0x0006B658
		// (set) Token: 0x060021AB RID: 8619 RVA: 0x0006D470 File Offset: 0x0006B670
		public RotationOrder rotationOrder
		{
			get
			{
				return (RotationOrder)this.GetRotationOrderInternal();
			}
			set
			{
				this.SetRotationOrderInternal(value);
			}
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x0006D47B File Offset: 0x0006B67B
		public int GetRotationOrderInternal()
		{
			return Transform.GetRotationOrderInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x0006D48D File Offset: 0x0006B68D
		public void SetRotationOrderInternal(RotationOrder rotationOrder)
		{
			Transform.SetRotationOrderInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), rotationOrder);
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x0006D4A3 File Offset: 0x0006B6A3
		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			this.SetPositionAndRotation_Injected(ref position, ref rotation);
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x0006D4AF File Offset: 0x0006B6AF
		public void SetLocalPositionAndRotation(Vector3 localPosition, Quaternion localRotation)
		{
			this.SetLocalPositionAndRotation_Injected(ref localPosition, ref localRotation);
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x0006D4BB File Offset: 0x0006B6BB
		public void GetPositionAndRotation(out Vector3 position, out Quaternion rotation)
		{
			Transform.GetPositionAndRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out position, out rotation);
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x0006D4D5 File Offset: 0x0006B6D5
		public void GetLocalPositionAndRotation(out Vector3 localPosition, out Quaternion localRotation)
		{
			Transform.GetLocalPositionAndRotationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out localPosition, out localRotation);
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x0006D4EF File Offset: 0x0006B6EF
		public void Translate(Vector3 translation)
		{
			this.Translate(translation, Space.Self);
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x0006D4FB File Offset: 0x0006B6FB
		public void Translate(float x, float y, float z, Space relativeTo)
		{
			this.Translate(new Vector3(x, y, z), relativeTo);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x0006D510 File Offset: 0x0006B710
		public void Translate(Vector3 translation, Transform relativeTo)
		{
			bool flag = relativeTo;
			if (flag)
			{
				this.position += relativeTo.TransformDirection(translation);
			}
			else
			{
				this.position += translation;
			}
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x0006D556 File Offset: 0x0006B756
		public void Translate(float x, float y, float z, Transform relativeTo)
		{
			this.Translate(new Vector3(x, y, z), relativeTo);
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x0006D56A File Offset: 0x0006B76A
		public void RotateAroundInternal(Vector3 axis, float angle)
		{
			this.RotateAroundInternal_Injected(ref axis, angle);
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0006D578 File Offset: 0x0006B778
		public void Rotate(Vector3 axis, float angle, Space relativeTo)
		{
			bool flag = relativeTo == Space.Self;
			if (flag)
			{
				this.RotateAroundInternal(base.transform.TransformDirection(axis), angle * 0.017453292f);
			}
			else
			{
				this.RotateAroundInternal(axis, angle * 0.017453292f);
			}
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x0006D5B9 File Offset: 0x0006B7B9
		public void Rotate(Vector3 axis, float angle)
		{
			this.Rotate(axis, angle, Space.Self);
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x0006D5C8 File Offset: 0x0006B7C8
		public void RotateAround(Vector3 point, Vector3 axis, float angle)
		{
			Vector3 vector = this.position;
			Quaternion quaternion = Quaternion.AngleAxis(angle, axis);
			Vector3 vector2 = vector - point;
			vector2 = quaternion * vector2;
			vector = point + vector2;
			this.position = vector;
			this.RotateAroundInternal(axis, angle * 0.017453292f);
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x0006D614 File Offset: 0x0006B814
		public void LookAt(Transform target, Vector3 worldUp)
		{
			bool flag = target;
			if (flag)
			{
				this.LookAt(target.position, worldUp);
			}
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x0006D63C File Offset: 0x0006B83C
		public void LookAt(Transform target)
		{
			bool flag = target;
			if (flag)
			{
				this.LookAt(target.position, Vector3.up);
			}
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x0006D666 File Offset: 0x0006B866
		public void LookAt(Vector3 worldPosition, Vector3 worldUp)
		{
			this.Internal_LookAt(worldPosition, worldUp);
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x0006D672 File Offset: 0x0006B872
		public void LookAt(Vector3 worldPosition)
		{
			this.Internal_LookAt(worldPosition, Vector3.up);
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x0006D682 File Offset: 0x0006B882
		public void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp)
		{
			this.Internal_LookAt_Injected(ref worldPosition, ref worldUp);
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x0006D690 File Offset: 0x0006B890
		public Vector3 TransformDirection(float x, float y, float z)
		{
			return this.TransformDirection(new Vector3(x, y, z));
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x0006D6B0 File Offset: 0x0006B8B0
		public Vector3 InverseTransformDirection(float x, float y, float z)
		{
			return this.InverseTransformDirection(new Vector3(x, y, z));
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x0006D6D0 File Offset: 0x0006B8D0
		public Vector3 TransformVector(float x, float y, float z)
		{
			return this.TransformVector(new Vector3(x, y, z));
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x0006D6F0 File Offset: 0x0006B8F0
		public Vector3 InverseTransformVector(Vector3 vector)
		{
			Vector3 vector2;
			this.InverseTransformVector_Injected(ref vector, out vector2);
			return vector2;
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x0006D708 File Offset: 0x0006B908
		public Vector3 InverseTransformVector(float x, float y, float z)
		{
			return this.InverseTransformVector(new Vector3(x, y, z));
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x0006D728 File Offset: 0x0006B928
		public Vector3 InverseTransformPoint(float x, float y, float z)
		{
			return this.InverseTransformPoint(new Vector3(x, y, z));
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x0006D748 File Offset: 0x0006B948
		public void DetachChildren()
		{
			Transform.DetachChildrenDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x0006D75A File Offset: 0x0006B95A
		public void MoveAfterSibling(Transform transform, bool notifyEditorAndMarkDirty)
		{
			Transform.MoveAfterSiblingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(transform), notifyEditorAndMarkDirty);
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x0006D779 File Offset: 0x0006B979
		public void SendTransformChangedScale()
		{
			Transform.SendTransformChangedScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x0006D78C File Offset: 0x0006B98C
		public Transform FindChild(string n)
		{
			return this.Find(n);
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x0006D7A5 File Offset: 0x0006B9A5
		public void RotateAround(Vector3 axis, float angle)
		{
			this.RotateAround_Injected(ref axis, angle);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x0006D7B0 File Offset: 0x0006B9B0
		public void RotateAroundLocal(Vector3 axis, float angle)
		{
			this.RotateAroundLocal_Injected(ref axis, angle);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x0006D7BB File Offset: 0x0006B9BB
		public int GetChildCount()
		{
			return Transform.GetChildCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x0006D7D0 File Offset: 0x0006B9D0
		// (set) Token: 0x060021CD RID: 8653 RVA: 0x0006D7E8 File Offset: 0x0006B9E8
		public int hierarchyCapacity
		{
			get
			{
				return this.internal_getHierarchyCapacity();
			}
			set
			{
				this.internal_setHierarchyCapacity(value);
			}
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x0006D7F3 File Offset: 0x0006B9F3
		public int internal_getHierarchyCapacity()
		{
			return Transform.internal_getHierarchyCapacityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x0006D805 File Offset: 0x0006BA05
		public void internal_setHierarchyCapacity(int value)
		{
			Transform.internal_setHierarchyCapacityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x0006D81C File Offset: 0x0006BA1C
		public int hierarchyCount
		{
			get
			{
				return this.internal_getHierarchyCount();
			}
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x0006D834 File Offset: 0x0006BA34
		public int internal_getHierarchyCount()
		{
			return Transform.internal_getHierarchyCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x0006D846 File Offset: 0x0006BA46
		public bool IsNonUniformScaleTransform()
		{
			return Transform.IsNonUniformScaleTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060021D3 RID: 8659 RVA: 0x0006D858 File Offset: 0x0006BA58
		// (set) Token: 0x060021D4 RID: 8660 RVA: 0x0006D860 File Offset: 0x0006BA60
		public bool constrainProportionsScale
		{
			get
			{
				return this.IsConstrainProportionsScale();
			}
			set
			{
				this.SetConstrainProportionsScale(value);
			}
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x0006D86A File Offset: 0x0006BA6A
		public void SetConstrainProportionsScale(bool isLinked)
		{
			Transform.SetConstrainProportionsScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), isLinked);
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x0006D880 File Offset: 0x0006BA80
		public bool IsConstrainProportionsScale()
		{
			return Transform.IsConstrainProportionsScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x0006D892 File Offset: 0x0006BA92
		public void GetLocalEulerAngles_Injected(RotationOrder order, out Vector3 ret)
		{
			Transform.GetLocalEulerAngles_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), order, out ret);
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x0006D8AC File Offset: 0x0006BAAC
		public void SetLocalEulerAngles_Injected(ref Vector3 euler, RotationOrder order)
		{
			Transform.SetLocalEulerAngles_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref euler, order);
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x0006D8C6 File Offset: 0x0006BAC6
		public void SetLocalEulerHint_Injected(ref Vector3 euler)
		{
			Transform.SetLocalEulerHint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref euler);
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x0006D8DC File Offset: 0x0006BADC
		public void SetPositionAndRotation_Injected(ref Vector3 position, ref Quaternion rotation)
		{
			Transform.SetPositionAndRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, ref rotation);
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x0006D8F6 File Offset: 0x0006BAF6
		public void SetLocalPositionAndRotation_Injected(ref Vector3 localPosition, ref Quaternion localRotation)
		{
			Transform.SetLocalPositionAndRotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref localPosition, ref localRotation);
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x0006D910 File Offset: 0x0006BB10
		public void RotateAroundInternal_Injected(ref Vector3 axis, float angle)
		{
			Transform.RotateAroundInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref axis, angle);
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x0006D92A File Offset: 0x0006BB2A
		public void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp)
		{
			Transform.Internal_LookAt_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref worldPosition, ref worldUp);
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x0006D944 File Offset: 0x0006BB44
		public void InverseTransformVector_Injected(ref Vector3 vector, out Vector3 ret)
		{
			Transform.InverseTransformVector_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref vector, out ret);
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x0006D95E File Offset: 0x0006BB5E
		public void RotateAround_Injected(ref Vector3 axis, float angle)
		{
			Transform.RotateAround_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref axis, angle);
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x0006D978 File Offset: 0x0006BB78
		public void RotateAroundLocal_Injected(ref Vector3 axis, float angle)
		{
			Transform.RotateAroundLocal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref axis, angle);
		}

		// Token: 0x040014CE RID: 5326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040014CF RID: 5327
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_get_Vector3_0;

		// Token: 0x040014D0 RID: 5328
		private static readonly IntPtr NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0;

		// Token: 0x040014D1 RID: 5329
		private static readonly IntPtr NativeMethodInfoPtr_get_localPosition_Public_get_Vector3_0;

		// Token: 0x040014D2 RID: 5330
		private static readonly IntPtr NativeMethodInfoPtr_set_localPosition_Public_set_Void_Vector3_0;

		// Token: 0x040014D3 RID: 5331
		private static readonly IntPtr NativeMethodInfoPtr_get_eulerAngles_Public_get_Vector3_0;

		// Token: 0x040014D4 RID: 5332
		private static readonly IntPtr NativeMethodInfoPtr_set_eulerAngles_Public_set_Void_Vector3_0;

		// Token: 0x040014D5 RID: 5333
		private static readonly IntPtr NativeMethodInfoPtr_get_localEulerAngles_Public_get_Vector3_0;

		// Token: 0x040014D6 RID: 5334
		private static readonly IntPtr NativeMethodInfoPtr_set_localEulerAngles_Public_set_Void_Vector3_0;

		// Token: 0x040014D7 RID: 5335
		private static readonly IntPtr NativeMethodInfoPtr_get_right_Public_get_Vector3_0;

		// Token: 0x040014D8 RID: 5336
		private static readonly IntPtr NativeMethodInfoPtr_get_up_Public_get_Vector3_0;

		// Token: 0x040014D9 RID: 5337
		private static readonly IntPtr NativeMethodInfoPtr_get_forward_Public_get_Vector3_0;

		// Token: 0x040014DA RID: 5338
		private static readonly IntPtr NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0;

		// Token: 0x040014DB RID: 5339
		private static readonly IntPtr NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0;

		// Token: 0x040014DC RID: 5340
		private static readonly IntPtr NativeMethodInfoPtr_get_localRotation_Public_get_Quaternion_0;

		// Token: 0x040014DD RID: 5341
		private static readonly IntPtr NativeMethodInfoPtr_set_localRotation_Public_set_Void_Quaternion_0;

		// Token: 0x040014DE RID: 5342
		private static readonly IntPtr NativeMethodInfoPtr_get_localScale_Public_get_Vector3_0;

		// Token: 0x040014DF RID: 5343
		private static readonly IntPtr NativeMethodInfoPtr_set_localScale_Public_set_Void_Vector3_0;

		// Token: 0x040014E0 RID: 5344
		private static readonly IntPtr NativeMethodInfoPtr_get_parent_Public_get_Transform_0;

		// Token: 0x040014E1 RID: 5345
		private static readonly IntPtr NativeMethodInfoPtr_set_parent_Public_set_Void_Transform_0;

		// Token: 0x040014E2 RID: 5346
		private static readonly IntPtr NativeMethodInfoPtr_get_parentInternal_Internal_get_Transform_0;

		// Token: 0x040014E3 RID: 5347
		private static readonly IntPtr NativeMethodInfoPtr_set_parentInternal_Internal_set_Void_Transform_0;

		// Token: 0x040014E4 RID: 5348
		private static readonly IntPtr NativeMethodInfoPtr_GetParent_Private_Transform_0;

		// Token: 0x040014E5 RID: 5349
		private static readonly IntPtr NativeMethodInfoPtr_SetParent_Public_Void_Transform_0;

		// Token: 0x040014E6 RID: 5350
		private static readonly IntPtr NativeMethodInfoPtr_SetParent_Public_Void_Transform_Boolean_0;

		// Token: 0x040014E7 RID: 5351
		private static readonly IntPtr NativeMethodInfoPtr_get_worldToLocalMatrix_Public_get_Matrix4x4_0;

		// Token: 0x040014E8 RID: 5352
		private static readonly IntPtr NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0;

		// Token: 0x040014E9 RID: 5353
		private static readonly IntPtr NativeMethodInfoPtr_Translate_Public_Void_Vector3_Space_0;

		// Token: 0x040014EA RID: 5354
		private static readonly IntPtr NativeMethodInfoPtr_Translate_Public_Void_Single_Single_Single_0;

		// Token: 0x040014EB RID: 5355
		private static readonly IntPtr NativeMethodInfoPtr_Rotate_Public_Void_Vector3_Space_0;

		// Token: 0x040014EC RID: 5356
		private static readonly IntPtr NativeMethodInfoPtr_Rotate_Public_Void_Vector3_0;

		// Token: 0x040014ED RID: 5357
		private static readonly IntPtr NativeMethodInfoPtr_Rotate_Public_Void_Single_Single_Single_Space_0;

		// Token: 0x040014EE RID: 5358
		private static readonly IntPtr NativeMethodInfoPtr_Rotate_Public_Void_Single_Single_Single_0;

		// Token: 0x040014EF RID: 5359
		private static readonly IntPtr NativeMethodInfoPtr_TransformDirection_Public_Vector3_Vector3_0;

		// Token: 0x040014F0 RID: 5360
		private static readonly IntPtr NativeMethodInfoPtr_InverseTransformDirection_Public_Vector3_Vector3_0;

		// Token: 0x040014F1 RID: 5361
		private static readonly IntPtr NativeMethodInfoPtr_TransformVector_Public_Vector3_Vector3_0;

		// Token: 0x040014F2 RID: 5362
		private static readonly IntPtr NativeMethodInfoPtr_TransformPoint_Public_Vector3_Vector3_0;

		// Token: 0x040014F3 RID: 5363
		private static readonly IntPtr NativeMethodInfoPtr_TransformPoint_Public_Vector3_Single_Single_Single_0;

		// Token: 0x040014F4 RID: 5364
		private static readonly IntPtr NativeMethodInfoPtr_InverseTransformPoint_Public_Vector3_Vector3_0;

		// Token: 0x040014F5 RID: 5365
		private static readonly IntPtr NativeMethodInfoPtr_get_root_Public_get_Transform_0;

		// Token: 0x040014F6 RID: 5366
		private static readonly IntPtr NativeMethodInfoPtr_GetRoot_Private_Transform_0;

		// Token: 0x040014F7 RID: 5367
		private static readonly IntPtr NativeMethodInfoPtr_get_childCount_Public_get_Int32_0;

		// Token: 0x040014F8 RID: 5368
		private static readonly IntPtr NativeMethodInfoPtr_SetAsFirstSibling_Public_Void_0;

		// Token: 0x040014F9 RID: 5369
		private static readonly IntPtr NativeMethodInfoPtr_SetAsLastSibling_Public_Void_0;

		// Token: 0x040014FA RID: 5370
		private static readonly IntPtr NativeMethodInfoPtr_SetSiblingIndex_Public_Void_Int32_0;

		// Token: 0x040014FB RID: 5371
		private static readonly IntPtr NativeMethodInfoPtr_GetSiblingIndex_Public_Int32_0;

		// Token: 0x040014FC RID: 5372
		private static readonly IntPtr NativeMethodInfoPtr_FindRelativeTransformWithPath_Private_Static_Transform_Transform_String_Boolean_0;

		// Token: 0x040014FD RID: 5373
		private static readonly IntPtr NativeMethodInfoPtr_Find_Public_Transform_String_0;

		// Token: 0x040014FE RID: 5374
		private static readonly IntPtr NativeMethodInfoPtr_get_lossyScale_Public_get_Vector3_0;

		// Token: 0x040014FF RID: 5375
		private static readonly IntPtr NativeMethodInfoPtr_IsChildOf_Public_Boolean_Transform_0;

		// Token: 0x04001500 RID: 5376
		private static readonly IntPtr NativeMethodInfoPtr_get_hasChanged_Public_get_Boolean_0;

		// Token: 0x04001501 RID: 5377
		private static readonly IntPtr NativeMethodInfoPtr_set_hasChanged_Public_set_Void_Boolean_0;

		// Token: 0x04001502 RID: 5378
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04001503 RID: 5379
		private static readonly IntPtr NativeMethodInfoPtr_GetChild_Public_Transform_Int32_0;

		// Token: 0x04001504 RID: 5380
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04001505 RID: 5381
		private static readonly IntPtr NativeMethodInfoPtr_set_position_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04001506 RID: 5382
		private static readonly IntPtr NativeMethodInfoPtr_get_localPosition_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04001507 RID: 5383
		private static readonly IntPtr NativeMethodInfoPtr_set_localPosition_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04001508 RID: 5384
		private static readonly IntPtr NativeMethodInfoPtr_get_rotation_Injected_Private_Void_byref_Quaternion_0;

		// Token: 0x04001509 RID: 5385
		private static readonly IntPtr NativeMethodInfoPtr_set_rotation_Injected_Private_Void_byref_Quaternion_0;

		// Token: 0x0400150A RID: 5386
		private static readonly IntPtr NativeMethodInfoPtr_get_localRotation_Injected_Private_Void_byref_Quaternion_0;

		// Token: 0x0400150B RID: 5387
		private static readonly IntPtr NativeMethodInfoPtr_set_localRotation_Injected_Private_Void_byref_Quaternion_0;

		// Token: 0x0400150C RID: 5388
		private static readonly IntPtr NativeMethodInfoPtr_get_localScale_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x0400150D RID: 5389
		private static readonly IntPtr NativeMethodInfoPtr_set_localScale_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x0400150E RID: 5390
		private static readonly IntPtr NativeMethodInfoPtr_get_worldToLocalMatrix_Injected_Private_Void_byref_Matrix4x4_0;

		// Token: 0x0400150F RID: 5391
		private static readonly IntPtr NativeMethodInfoPtr_get_localToWorldMatrix_Injected_Private_Void_byref_Matrix4x4_0;

		// Token: 0x04001510 RID: 5392
		private static readonly IntPtr NativeMethodInfoPtr_TransformDirection_Injected_Private_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x04001511 RID: 5393
		private static readonly IntPtr NativeMethodInfoPtr_InverseTransformDirection_Injected_Private_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x04001512 RID: 5394
		private static readonly IntPtr NativeMethodInfoPtr_TransformVector_Injected_Private_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x04001513 RID: 5395
		private static readonly IntPtr NativeMethodInfoPtr_TransformPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x04001514 RID: 5396
		private static readonly IntPtr NativeMethodInfoPtr_InverseTransformPoint_Injected_Private_Void_byref_Vector3_byref_Vector3_0;

		// Token: 0x04001515 RID: 5397
		private static readonly IntPtr NativeMethodInfoPtr_get_lossyScale_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04001516 RID: 5398
		private static readonly Transform.GetRotationOrderInternalDelegate GetRotationOrderInternalDelegateField;

		// Token: 0x04001517 RID: 5399
		private static readonly Transform.SetRotationOrderInternalDelegate SetRotationOrderInternalDelegateField;

		// Token: 0x04001518 RID: 5400
		private static readonly Transform.GetPositionAndRotationDelegate GetPositionAndRotationDelegateField;

		// Token: 0x04001519 RID: 5401
		private static readonly Transform.GetLocalPositionAndRotationDelegate GetLocalPositionAndRotationDelegateField;

		// Token: 0x0400151A RID: 5402
		private static readonly Transform.DetachChildrenDelegate DetachChildrenDelegateField;

		// Token: 0x0400151B RID: 5403
		private static readonly Transform.MoveAfterSiblingDelegate MoveAfterSiblingDelegateField;

		// Token: 0x0400151C RID: 5404
		private static readonly Transform.SendTransformChangedScaleDelegate SendTransformChangedScaleDelegateField;

		// Token: 0x0400151D RID: 5405
		private static readonly Transform.GetChildCountDelegate GetChildCountDelegateField;

		// Token: 0x0400151E RID: 5406
		private static readonly Transform.internal_getHierarchyCapacityDelegate internal_getHierarchyCapacityDelegateField;

		// Token: 0x0400151F RID: 5407
		private static readonly Transform.internal_setHierarchyCapacityDelegate internal_setHierarchyCapacityDelegateField;

		// Token: 0x04001520 RID: 5408
		private static readonly Transform.internal_getHierarchyCountDelegate internal_getHierarchyCountDelegateField;

		// Token: 0x04001521 RID: 5409
		private static readonly Transform.IsNonUniformScaleTransformDelegate IsNonUniformScaleTransformDelegateField;

		// Token: 0x04001522 RID: 5410
		private static readonly Transform.SetConstrainProportionsScaleDelegate SetConstrainProportionsScaleDelegateField;

		// Token: 0x04001523 RID: 5411
		private static readonly Transform.IsConstrainProportionsScaleDelegate IsConstrainProportionsScaleDelegateField;

		// Token: 0x04001524 RID: 5412
		private static readonly Transform.GetLocalEulerAngles_InjectedDelegate GetLocalEulerAngles_InjectedDelegateField;

		// Token: 0x04001525 RID: 5413
		private static readonly Transform.SetLocalEulerAngles_InjectedDelegate SetLocalEulerAngles_InjectedDelegateField;

		// Token: 0x04001526 RID: 5414
		private static readonly Transform.SetLocalEulerHint_InjectedDelegate SetLocalEulerHint_InjectedDelegateField;

		// Token: 0x04001527 RID: 5415
		private static readonly Transform.SetPositionAndRotation_InjectedDelegate SetPositionAndRotation_InjectedDelegateField;

		// Token: 0x04001528 RID: 5416
		private static readonly Transform.SetLocalPositionAndRotation_InjectedDelegate SetLocalPositionAndRotation_InjectedDelegateField;

		// Token: 0x04001529 RID: 5417
		private static readonly Transform.RotateAroundInternal_InjectedDelegate RotateAroundInternal_InjectedDelegateField;

		// Token: 0x0400152A RID: 5418
		private static readonly Transform.Internal_LookAt_InjectedDelegate Internal_LookAt_InjectedDelegateField;

		// Token: 0x0400152B RID: 5419
		private static readonly Transform.InverseTransformVector_InjectedDelegate InverseTransformVector_InjectedDelegateField;

		// Token: 0x0400152C RID: 5420
		private static readonly Transform.RotateAround_InjectedDelegate RotateAround_InjectedDelegateField;

		// Token: 0x0400152D RID: 5421
		private static readonly Transform.RotateAroundLocal_InjectedDelegate RotateAroundLocal_InjectedDelegateField;

		// Token: 0x02000645 RID: 1605
		public class Enumerator : Object
		{
			// Token: 0x060021E1 RID: 8673 RVA: 0x0006D994 File Offset: 0x0006BB94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Enumerator(Transform outer)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(outer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000522 RID: 1314
			// (get) Token: 0x060021E2 RID: 8674 RVA: 0x0006D9F8 File Offset: 0x0006BBF8
			public unsafe virtual Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 829502, XrefRangeEnd = 829505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060021E3 RID: 8675 RVA: 0x0006DA50 File Offset: 0x0006BC50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 829505, XrefRangeEnd = 829507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060021E4 RID: 8676 RVA: 0x0006DAA0 File Offset: 0x0006BCA0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 505479, RefRangeEnd = 505481, XrefRangeStart = 505479, XrefRangeEnd = 505481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Transform.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060021E5 RID: 8677 RVA: 0x0006DAE4 File Offset: 0x0006BCE4
			// Note: this type is marked as 'beforefieldinit'.
			static Enumerator()
			{
				Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Transform>.NativeClassPtr, "Enumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr);
				Transform.Enumerator.NativeFieldInfoPtr_outer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr, "outer");
				Transform.Enumerator.NativeFieldInfoPtr_currentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr, "currentIndex");
				Transform.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr, 100665874);
				Transform.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr, 100665875);
				Transform.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr, 100665876);
				Transform.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Transform.Enumerator>.NativeClassPtr, 100665877);
			}

			// Token: 0x060021E6 RID: 8678 RVA: 0x000039F2 File Offset: 0x00001BF2
			public Enumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000520 RID: 1312
			// (get) Token: 0x060021E7 RID: 8679 RVA: 0x0006DB88 File Offset: 0x0006BD88
			// (set) Token: 0x060021E8 RID: 8680 RVA: 0x0006DBBC File Offset: 0x0006BDBC
			public unsafe Transform outer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Transform.Enumerator.NativeFieldInfoPtr_outer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Transform.Enumerator.NativeFieldInfoPtr_outer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000521 RID: 1313
			// (get) Token: 0x060021E9 RID: 8681 RVA: 0x0006DBE4 File Offset: 0x0006BDE4
			// (set) Token: 0x060021EA RID: 8682 RVA: 0x0006DC0C File Offset: 0x0006BE0C
			public unsafe int currentIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Transform.Enumerator.NativeFieldInfoPtr_currentIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Transform.Enumerator.NativeFieldInfoPtr_currentIndex)) = value;
				}
			}

			// Token: 0x0400152E RID: 5422
			private static readonly IntPtr NativeFieldInfoPtr_outer;

			// Token: 0x0400152F RID: 5423
			private static readonly IntPtr NativeFieldInfoPtr_currentIndex;

			// Token: 0x04001530 RID: 5424
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Transform_0;

			// Token: 0x04001531 RID: 5425
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x04001532 RID: 5426
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x04001533 RID: 5427
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
		}

		// Token: 0x02000646 RID: 1606
		// (Invoke) Token: 0x060021EC RID: 8684
		private delegate int GetRotationOrderInternalDelegate(IntPtr @this);

		// Token: 0x02000647 RID: 1607
		// (Invoke) Token: 0x060021EE RID: 8686
		private delegate void SetRotationOrderInternalDelegate(IntPtr @this, RotationOrder rotationOrder);

		// Token: 0x02000648 RID: 1608
		// (Invoke) Token: 0x060021F0 RID: 8688
		private delegate void GetPositionAndRotationDelegate(IntPtr @this, [Out] IntPtr position, [Out] IntPtr rotation);

		// Token: 0x02000649 RID: 1609
		// (Invoke) Token: 0x060021F2 RID: 8690
		private delegate void GetLocalPositionAndRotationDelegate(IntPtr @this, [Out] IntPtr localPosition, [Out] IntPtr localRotation);

		// Token: 0x0200064A RID: 1610
		// (Invoke) Token: 0x060021F4 RID: 8692
		private delegate void DetachChildrenDelegate(IntPtr @this);

		// Token: 0x0200064B RID: 1611
		// (Invoke) Token: 0x060021F6 RID: 8694
		private delegate void MoveAfterSiblingDelegate(IntPtr @this, IntPtr transform, bool notifyEditorAndMarkDirty);

		// Token: 0x0200064C RID: 1612
		// (Invoke) Token: 0x060021F8 RID: 8696
		private delegate void SendTransformChangedScaleDelegate(IntPtr @this);

		// Token: 0x0200064D RID: 1613
		// (Invoke) Token: 0x060021FA RID: 8698
		private delegate int GetChildCountDelegate(IntPtr @this);

		// Token: 0x0200064E RID: 1614
		// (Invoke) Token: 0x060021FC RID: 8700
		private delegate int internal_getHierarchyCapacityDelegate(IntPtr @this);

		// Token: 0x0200064F RID: 1615
		// (Invoke) Token: 0x060021FE RID: 8702
		private delegate void internal_setHierarchyCapacityDelegate(IntPtr @this, int value);

		// Token: 0x02000650 RID: 1616
		// (Invoke) Token: 0x06002200 RID: 8704
		private delegate int internal_getHierarchyCountDelegate(IntPtr @this);

		// Token: 0x02000651 RID: 1617
		// (Invoke) Token: 0x06002202 RID: 8706
		private delegate bool IsNonUniformScaleTransformDelegate(IntPtr @this);

		// Token: 0x02000652 RID: 1618
		// (Invoke) Token: 0x06002204 RID: 8708
		private delegate void SetConstrainProportionsScaleDelegate(IntPtr @this, bool isLinked);

		// Token: 0x02000653 RID: 1619
		// (Invoke) Token: 0x06002206 RID: 8710
		private delegate bool IsConstrainProportionsScaleDelegate(IntPtr @this);

		// Token: 0x02000654 RID: 1620
		// (Invoke) Token: 0x06002208 RID: 8712
		private delegate void GetLocalEulerAngles_InjectedDelegate(IntPtr @this, RotationOrder order, [Out] IntPtr ret);

		// Token: 0x02000655 RID: 1621
		// (Invoke) Token: 0x0600220A RID: 8714
		private delegate void SetLocalEulerAngles_InjectedDelegate(IntPtr @this, IntPtr euler, RotationOrder order);

		// Token: 0x02000656 RID: 1622
		// (Invoke) Token: 0x0600220C RID: 8716
		private delegate void SetLocalEulerHint_InjectedDelegate(IntPtr @this, IntPtr euler);

		// Token: 0x02000657 RID: 1623
		// (Invoke) Token: 0x0600220E RID: 8718
		private delegate void SetPositionAndRotation_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr rotation);

		// Token: 0x02000658 RID: 1624
		// (Invoke) Token: 0x06002210 RID: 8720
		private delegate void SetLocalPositionAndRotation_InjectedDelegate(IntPtr @this, IntPtr localPosition, IntPtr localRotation);

		// Token: 0x02000659 RID: 1625
		// (Invoke) Token: 0x06002212 RID: 8722
		private delegate void RotateAroundInternal_InjectedDelegate(IntPtr @this, IntPtr axis, float angle);

		// Token: 0x0200065A RID: 1626
		// (Invoke) Token: 0x06002214 RID: 8724
		private delegate void Internal_LookAt_InjectedDelegate(IntPtr @this, IntPtr worldPosition, IntPtr worldUp);

		// Token: 0x0200065B RID: 1627
		// (Invoke) Token: 0x06002216 RID: 8726
		private delegate void InverseTransformVector_InjectedDelegate(IntPtr @this, IntPtr vector, [Out] IntPtr ret);

		// Token: 0x0200065C RID: 1628
		// (Invoke) Token: 0x06002218 RID: 8728
		private delegate void RotateAround_InjectedDelegate(IntPtr @this, IntPtr axis, float angle);

		// Token: 0x0200065D RID: 1629
		// (Invoke) Token: 0x0600221A RID: 8730
		private delegate void RotateAroundLocal_InjectedDelegate(IntPtr @this, IntPtr axis, float angle);
	}
}
