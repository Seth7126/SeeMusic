using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x02000168 RID: 360
	public sealed class VolumeManager : Object
	{
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x000561E0 File Offset: 0x000543E0
		public unsafe static VolumeManager instance
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 937741, RefRangeEnd = 937755, XrefRangeStart = 937733, XrefRangeEnd = 937741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_get_instance_Public_Static_get_VolumeManager_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeManager>(intPtr3) : null;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00056228 File Offset: 0x00054428
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x00056280 File Offset: 0x00054480
		public unsafe VolumeStack stack
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_get_stack_Public_get_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeStack>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_set_stack_Public_set_Void_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x000562DC File Offset: 0x000544DC
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x00056334 File Offset: 0x00054534
		public unsafe IEnumerable<Type> baseComponentTypes
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_get_baseComponentTypes_Public_get_IEnumerable_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937755, XrefRangeEnd = 937759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_set_baseComponentTypes_Private_set_Void_IEnumerable_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x00056390 File Offset: 0x00054590
		// (set) Token: 0x0600119E RID: 4510 RVA: 0x000563E8 File Offset: 0x000545E8
		public unsafe Il2CppReferenceArray<Type> baseComponentTypeArray
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_get_baseComponentTypeArray_Public_get_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_set_baseComponentTypeArray_Private_set_Void_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00056444 File Offset: 0x00054644
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 937811, RefRangeEnd = 937812, XrefRangeStart = 937759, XrefRangeEnd = 937811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00056490 File Offset: 0x00054690
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 937824, RefRangeEnd = 937825, XrefRangeStart = 937812, XrefRangeEnd = 937824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeStack CreateStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_CreateStack_Public_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeStack>(intPtr3) : null;
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x000564E8 File Offset: 0x000546E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 937826, RefRangeEnd = 937827, XrefRangeStart = 937825, XrefRangeEnd = 937826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetMainStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_ResetMainStack_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0005652C File Offset: 0x0005472C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937827, XrefRangeEnd = 937829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyStack(VolumeStack stack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_DestroyStack_Public_Void_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00056588 File Offset: 0x00054788
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 937872, RefRangeEnd = 937874, XrefRangeStart = 937829, XrefRangeEnd = 937872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReloadBaseTypes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_ReloadBaseTypes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x000565CC File Offset: 0x000547CC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 937899, RefRangeEnd = 937903, XrefRangeStart = 937874, XrefRangeEnd = 937899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Register(Volume volume, int layer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(volume);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_Register_Public_Void_Volume_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00056638 File Offset: 0x00054838
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 937924, RefRangeEnd = 937928, XrefRangeStart = 937903, XrefRangeEnd = 937924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unregister(Volume volume, int layer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(volume);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_Unregister_Public_Void_Volume_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x000566A4 File Offset: 0x000548A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937928, XrefRangeEnd = 937958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsComponentActiveInMask<T>(LayerMask layerMask) where T : VolumeComponent
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.MethodInfoStoreGeneric_IsComponentActiveInMask_Public_Boolean_LayerMask_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00056708 File Offset: 0x00054908
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 937976, RefRangeEnd = 937978, XrefRangeStart = 937958, XrefRangeEnd = 937976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLayerDirty(int layer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_SetLayerDirty_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0005675C File Offset: 0x0005495C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937978, XrefRangeEnd = 937980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVolumeLayer(Volume volume, int prevLayer, int newLayer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(volume);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prevLayer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newLayer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_UpdateVolumeLayer_Internal_Void_Volume_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x000567DC File Offset: 0x000549DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 937996, RefRangeEnd = 937998, XrefRangeStart = 937980, XrefRangeEnd = 937996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OverrideData(VolumeStack stack, List<VolumeComponent> components, float interpFactor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(components);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interpFactor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_OverrideData_Private_Void_VolumeStack_List_1_VolumeComponent_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00056860 File Offset: 0x00054A60
		[CallerCount(0)]
		public unsafe void ReplaceData(VolumeStack stack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_ReplaceData_Private_Void_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000568BC File Offset: 0x00054ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937998, XrefRangeEnd = 938007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckBaseTypes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_CheckBaseTypes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00056900 File Offset: 0x00054B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938007, XrefRangeEnd = 938036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckStack(VolumeStack stack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_CheckStack_Public_Void_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0005695C File Offset: 0x00054B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938036, XrefRangeEnd = 938037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckUpdateRequired(VolumeStack stack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_CheckUpdateRequired_Private_Boolean_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x000569C4 File Offset: 0x00054BC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 938038, RefRangeEnd = 938039, XrefRangeStart = 938037, XrefRangeEnd = 938038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(Transform trigger, LayerMask layerMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trigger);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_Update_Public_Void_Transform_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00056A30 File Offset: 0x00054C30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 938105, RefRangeEnd = 938107, XrefRangeStart = 938039, XrefRangeEnd = 938105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(VolumeStack stack, Transform trigger, LayerMask layerMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(trigger);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_Update_Public_Void_VolumeStack_Transform_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x00056AB4 File Offset: 0x00054CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938107, XrefRangeEnd = 938130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Volume> GetVolumes(LayerMask layerMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_GetVolumes_Public_Il2CppReferenceArray_1_Volume_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Volume>>(intPtr3) : null;
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00056B1C File Offset: 0x00054D1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 938192, RefRangeEnd = 938194, XrefRangeStart = 938130, XrefRangeEnd = 938192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<Volume> GrabVolumes(LayerMask mask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_GrabVolumes_Private_List_1_Volume_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Volume>>(intPtr3) : null;
			}
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00056B84 File Offset: 0x00054D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938194, XrefRangeEnd = 938208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SortByPriority(List<Volume> volumes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(volumes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_SortByPriority_Private_Static_Void_List_1_Volume_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00056BD0 File Offset: 0x00054DD0
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsVolumeRenderedByCamera(Volume volume, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(volume);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.NativeMethodInfoPtr_IsVolumeRenderedByCamera_Private_Static_Boolean_Volume_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00056C40 File Offset: 0x00054E40
		// Note: this type is marked as 'beforefieldinit'.
		static VolumeManager()
		{
			Il2CppClassPointerStore<VolumeManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "VolumeManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr);
			VolumeManager.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "s_Instance");
			VolumeManager.NativeFieldInfoPtr_field_Private_VolumeStack_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "<stack>k__BackingField");
			VolumeManager.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "<baseComponentTypeArray>k__BackingField");
			VolumeManager.NativeFieldInfoPtr_k_MaxLayerCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "k_MaxLayerCount");
			VolumeManager.NativeFieldInfoPtr_m_SortedVolumes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "m_SortedVolumes");
			VolumeManager.NativeFieldInfoPtr_m_Volumes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "m_Volumes");
			VolumeManager.NativeFieldInfoPtr_m_SortNeeded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "m_SortNeeded");
			VolumeManager.NativeFieldInfoPtr_m_ComponentsDefaultState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "m_ComponentsDefaultState");
			VolumeManager.NativeFieldInfoPtr_m_TempColliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "m_TempColliders");
			VolumeManager.NativeFieldInfoPtr_m_DefaultStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "m_DefaultStack");
			VolumeManager.NativeMethodInfoPtr_get_instance_Public_Static_get_VolumeManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665189);
			VolumeManager.NativeMethodInfoPtr_get_stack_Public_get_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665190);
			VolumeManager.NativeMethodInfoPtr_set_stack_Public_set_Void_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665191);
			VolumeManager.NativeMethodInfoPtr_get_baseComponentTypes_Public_get_IEnumerable_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665192);
			VolumeManager.NativeMethodInfoPtr_set_baseComponentTypes_Private_set_Void_IEnumerable_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665193);
			VolumeManager.NativeMethodInfoPtr_get_baseComponentTypeArray_Public_get_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665194);
			VolumeManager.NativeMethodInfoPtr_set_baseComponentTypeArray_Private_set_Void_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665195);
			VolumeManager.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665196);
			VolumeManager.NativeMethodInfoPtr_CreateStack_Public_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665197);
			VolumeManager.NativeMethodInfoPtr_ResetMainStack_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665198);
			VolumeManager.NativeMethodInfoPtr_DestroyStack_Public_Void_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665199);
			VolumeManager.NativeMethodInfoPtr_ReloadBaseTypes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665200);
			VolumeManager.NativeMethodInfoPtr_Register_Public_Void_Volume_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665201);
			VolumeManager.NativeMethodInfoPtr_Unregister_Public_Void_Volume_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665202);
			VolumeManager.NativeMethodInfoPtr_IsComponentActiveInMask_Public_Boolean_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665203);
			VolumeManager.NativeMethodInfoPtr_SetLayerDirty_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665204);
			VolumeManager.NativeMethodInfoPtr_UpdateVolumeLayer_Internal_Void_Volume_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665205);
			VolumeManager.NativeMethodInfoPtr_OverrideData_Private_Void_VolumeStack_List_1_VolumeComponent_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665206);
			VolumeManager.NativeMethodInfoPtr_ReplaceData_Private_Void_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665207);
			VolumeManager.NativeMethodInfoPtr_CheckBaseTypes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665208);
			VolumeManager.NativeMethodInfoPtr_CheckStack_Public_Void_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665209);
			VolumeManager.NativeMethodInfoPtr_CheckUpdateRequired_Private_Boolean_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665210);
			VolumeManager.NativeMethodInfoPtr_Update_Public_Void_Transform_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665211);
			VolumeManager.NativeMethodInfoPtr_Update_Public_Void_VolumeStack_Transform_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665212);
			VolumeManager.NativeMethodInfoPtr_GetVolumes_Public_Il2CppReferenceArray_1_Volume_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665213);
			VolumeManager.NativeMethodInfoPtr_GrabVolumes_Private_List_1_Volume_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665214);
			VolumeManager.NativeMethodInfoPtr_SortByPriority_Private_Static_Void_List_1_Volume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665215);
			VolumeManager.NativeMethodInfoPtr_IsVolumeRenderedByCamera_Private_Static_Boolean_Volume_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, 100665216);
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public VolumeManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x00056F68 File Offset: 0x00055168
		// (set) Token: 0x060011B7 RID: 4535 RVA: 0x00056F93 File Offset: 0x00055193
		public unsafe static Lazy<VolumeManager> s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VolumeManager.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lazy<VolumeManager>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VolumeManager.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x00056FA8 File Offset: 0x000551A8
		// (set) Token: 0x060011B9 RID: 4537 RVA: 0x00056FDC File Offset: 0x000551DC
		public unsafe VolumeStack field_Private_VolumeStack_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_field_Private_VolumeStack_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_field_Private_VolumeStack_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x00057004 File Offset: 0x00055204
		// (set) Token: 0x060011BB RID: 4539 RVA: 0x00057038 File Offset: 0x00055238
		public unsafe Il2CppReferenceArray<Type> field_Private_Il2CppReferenceArray_1_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x00057060 File Offset: 0x00055260
		// (set) Token: 0x060011BD RID: 4541 RVA: 0x0005707E File Offset: 0x0005527E
		public unsafe static int k_MaxLayerCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(VolumeManager.NativeFieldInfoPtr_k_MaxLayerCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VolumeManager.NativeFieldInfoPtr_k_MaxLayerCount, (void*)(&value));
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x00057090 File Offset: 0x00055290
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x000570C4 File Offset: 0x000552C4
		public unsafe Dictionary<int, List<Volume>> m_SortedVolumes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_SortedVolumes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, List<Volume>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_SortedVolumes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x000570EC File Offset: 0x000552EC
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x00057120 File Offset: 0x00055320
		public unsafe List<Volume> m_Volumes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_Volumes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Volume>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_Volumes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x00057148 File Offset: 0x00055348
		// (set) Token: 0x060011C3 RID: 4547 RVA: 0x0005717C File Offset: 0x0005537C
		public unsafe Dictionary<int, bool> m_SortNeeded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_SortNeeded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_SortNeeded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x000571A4 File Offset: 0x000553A4
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x000571D8 File Offset: 0x000553D8
		public unsafe List<VolumeComponent> m_ComponentsDefaultState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_ComponentsDefaultState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VolumeComponent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_ComponentsDefaultState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x00057200 File Offset: 0x00055400
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x00057234 File Offset: 0x00055434
		public unsafe List<Collider> m_TempColliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_TempColliders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Collider>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_TempColliders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0005725C File Offset: 0x0005545C
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00057290 File Offset: 0x00055490
		public unsafe VolumeStack m_DefaultStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_DefaultStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeManager.NativeFieldInfoPtr_m_DefaultStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CFC RID: 3324
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VolumeStack_0;

		// Token: 0x04000CFE RID: 3326
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxLayerCount;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeFieldInfoPtr_m_SortedVolumes;

		// Token: 0x04000D01 RID: 3329
		private static readonly IntPtr NativeFieldInfoPtr_m_Volumes;

		// Token: 0x04000D02 RID: 3330
		private static readonly IntPtr NativeFieldInfoPtr_m_SortNeeded;

		// Token: 0x04000D03 RID: 3331
		private static readonly IntPtr NativeFieldInfoPtr_m_ComponentsDefaultState;

		// Token: 0x04000D04 RID: 3332
		private static readonly IntPtr NativeFieldInfoPtr_m_TempColliders;

		// Token: 0x04000D05 RID: 3333
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultStack;

		// Token: 0x04000D06 RID: 3334
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_VolumeManager_0;

		// Token: 0x04000D07 RID: 3335
		private static readonly IntPtr NativeMethodInfoPtr_get_stack_Public_get_VolumeStack_0;

		// Token: 0x04000D08 RID: 3336
		private static readonly IntPtr NativeMethodInfoPtr_set_stack_Public_set_Void_VolumeStack_0;

		// Token: 0x04000D09 RID: 3337
		private static readonly IntPtr NativeMethodInfoPtr_get_baseComponentTypes_Public_get_IEnumerable_1_Type_0;

		// Token: 0x04000D0A RID: 3338
		private static readonly IntPtr NativeMethodInfoPtr_set_baseComponentTypes_Private_set_Void_IEnumerable_1_Type_0;

		// Token: 0x04000D0B RID: 3339
		private static readonly IntPtr NativeMethodInfoPtr_get_baseComponentTypeArray_Public_get_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000D0C RID: 3340
		private static readonly IntPtr NativeMethodInfoPtr_set_baseComponentTypeArray_Private_set_Void_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000D0D RID: 3341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000D0E RID: 3342
		private static readonly IntPtr NativeMethodInfoPtr_CreateStack_Public_VolumeStack_0;

		// Token: 0x04000D0F RID: 3343
		private static readonly IntPtr NativeMethodInfoPtr_ResetMainStack_Public_Void_0;

		// Token: 0x04000D10 RID: 3344
		private static readonly IntPtr NativeMethodInfoPtr_DestroyStack_Public_Void_VolumeStack_0;

		// Token: 0x04000D11 RID: 3345
		private static readonly IntPtr NativeMethodInfoPtr_ReloadBaseTypes_Private_Void_0;

		// Token: 0x04000D12 RID: 3346
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Void_Volume_Int32_0;

		// Token: 0x04000D13 RID: 3347
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Void_Volume_Int32_0;

		// Token: 0x04000D14 RID: 3348
		private static readonly IntPtr NativeMethodInfoPtr_IsComponentActiveInMask_Public_Boolean_LayerMask_0;

		// Token: 0x04000D15 RID: 3349
		private static readonly IntPtr NativeMethodInfoPtr_SetLayerDirty_Internal_Void_Int32_0;

		// Token: 0x04000D16 RID: 3350
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVolumeLayer_Internal_Void_Volume_Int32_Int32_0;

		// Token: 0x04000D17 RID: 3351
		private static readonly IntPtr NativeMethodInfoPtr_OverrideData_Private_Void_VolumeStack_List_1_VolumeComponent_Single_0;

		// Token: 0x04000D18 RID: 3352
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceData_Private_Void_VolumeStack_0;

		// Token: 0x04000D19 RID: 3353
		private static readonly IntPtr NativeMethodInfoPtr_CheckBaseTypes_Public_Void_0;

		// Token: 0x04000D1A RID: 3354
		private static readonly IntPtr NativeMethodInfoPtr_CheckStack_Public_Void_VolumeStack_0;

		// Token: 0x04000D1B RID: 3355
		private static readonly IntPtr NativeMethodInfoPtr_CheckUpdateRequired_Private_Boolean_VolumeStack_0;

		// Token: 0x04000D1C RID: 3356
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_Transform_LayerMask_0;

		// Token: 0x04000D1D RID: 3357
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_VolumeStack_Transform_LayerMask_0;

		// Token: 0x04000D1E RID: 3358
		private static readonly IntPtr NativeMethodInfoPtr_GetVolumes_Public_Il2CppReferenceArray_1_Volume_LayerMask_0;

		// Token: 0x04000D1F RID: 3359
		private static readonly IntPtr NativeMethodInfoPtr_GrabVolumes_Private_List_1_Volume_LayerMask_0;

		// Token: 0x04000D20 RID: 3360
		private static readonly IntPtr NativeMethodInfoPtr_SortByPriority_Private_Static_Void_List_1_Volume_0;

		// Token: 0x04000D21 RID: 3361
		private static readonly IntPtr NativeMethodInfoPtr_IsVolumeRenderedByCamera_Private_Static_Boolean_Volume_Camera_0;

		// Token: 0x02000169 RID: 361
		[ObfuscatedName("UnityEngine.Rendering.VolumeManager/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique : Object
		{
			// Token: 0x060011CA RID: 4554 RVA: 0x000572B8 File Offset: 0x000554B8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x00057304 File Offset: 0x00055504
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937724, XrefRangeEnd = 937725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ReloadBaseTypes_b__25_0(Type t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr__ReloadBaseTypes_b__25_0_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011CC RID: 4556 RVA: 0x0005736C File Offset: 0x0005556C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937725, XrefRangeEnd = 937729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetVolumes_b__38_0(Volume v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr__GetVolumes_b__38_0_Internal_Boolean_Volume_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011CD RID: 4557 RVA: 0x000573D4 File Offset: 0x000555D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937729, XrefRangeEnd = 937733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VolumeManager __cctor_b__42_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr___cctor_b__42_0_Internal_VolumeManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeManager>(intPtr3) : null;
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x0005742C File Offset: 0x0005562C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique()
			{
				Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VolumeManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr);
				VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr, "<>9");
				VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr, "<>9__25_0");
				VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr, "<>9__38_0");
				VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr, 100665219);
				VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr__ReloadBaseTypes_b__25_0_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr, 100665220);
				VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr__GetVolumes_b__38_0_Internal_Boolean_Volume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr, 100665221);
				VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeMethodInfoPtr___cctor_b__42_0_Internal_VolumeManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>.NativeClassPtr, 100665222);
			}

			// Token: 0x060011CF RID: 4559 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000507 RID: 1287
			// (get) Token: 0x060011D0 RID: 4560 RVA: 0x000574E4 File Offset: 0x000556E4
			// (set) Token: 0x060011D1 RID: 4561 RVA: 0x0005750F File Offset: 0x0005570F
			public unsafe static VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000508 RID: 1288
			// (get) Token: 0x060011D2 RID: 4562 RVA: 0x00057524 File Offset: 0x00055724
			// (set) Token: 0x060011D3 RID: 4563 RVA: 0x0005754F File Offset: 0x0005574F
			public unsafe static Func<Type, bool> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000509 RID: 1289
			// (get) Token: 0x060011D4 RID: 4564 RVA: 0x00057564 File Offset: 0x00055764
			// (set) Token: 0x060011D5 RID: 4565 RVA: 0x0005758F File Offset: 0x0005578F
			public unsafe static Predicate<Volume> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Volume>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VolumeManager.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoPr1VoUnique.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D22 RID: 3362
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000D23 RID: 3363
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x04000D24 RID: 3364
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x04000D25 RID: 3365
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000D26 RID: 3366
			private static readonly IntPtr NativeMethodInfoPtr__ReloadBaseTypes_b__25_0_Internal_Boolean_Type_0;

			// Token: 0x04000D27 RID: 3367
			private static readonly IntPtr NativeMethodInfoPtr__GetVolumes_b__38_0_Internal_Boolean_Volume_0;

			// Token: 0x04000D28 RID: 3368
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__42_0_Internal_VolumeManager_0;
		}

		// Token: 0x0200016A RID: 362
		private sealed class MethodInfoStoreGeneric_IsComponentActiveInMask_Public_Boolean_LayerMask_0<T>
		{
			// Token: 0x04000D29 RID: 3369
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VolumeManager.NativeMethodInfoPtr_IsComponentActiveInMask_Public_Boolean_LayerMask_0, Il2CppClassPointerStore<VolumeManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
