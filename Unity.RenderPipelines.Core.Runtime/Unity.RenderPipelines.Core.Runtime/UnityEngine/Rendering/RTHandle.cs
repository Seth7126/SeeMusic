using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000123 RID: 291
	public class RTHandle : Object
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x0003FC2C File Offset: 0x0003DE2C
		[CallerCount(0)]
		public unsafe void SetCustomHandleProperties([In] ref RTHandleProperties properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &properties;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_SetCustomHandleProperties_Public_Void_byref_RTHandleProperties_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0003FC84 File Offset: 0x0003DE84
		[CallerCount(0)]
		public unsafe void ClearCustomHandleProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_ClearCustomHandleProperties_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x0003FCC8 File Offset: 0x0003DEC8
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x0003FD18 File Offset: 0x0003DF18
		public unsafe Vector2 scaleFactor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_scaleFactor_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_set_scaleFactor_Internal_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0003FD6C File Offset: 0x0003DF6C
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x0003FDBC File Offset: 0x0003DFBC
		public unsafe bool useScaling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_useScaling_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_set_useScaling_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0003FE10 File Offset: 0x0003E010
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0003FE60 File Offset: 0x0003E060
		public unsafe Vector2Int referenceSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_referenceSize_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_set_referenceSize_Internal_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x0003FEB4 File Offset: 0x0003E0B4
		public unsafe RTHandleProperties rtHandleProperties
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 932568, RefRangeEnd = 932583, XrefRangeStart = 932568, XrefRangeEnd = 932568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_rtHandleProperties_Public_get_RTHandleProperties_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0003FF04 File Offset: 0x0003E104
		public unsafe RenderTexture rt
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_rt_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0003FF5C File Offset: 0x0003E15C
		public unsafe RenderTargetIdentifier nameID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_nameID_Public_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0003FFAC File Offset: 0x0003E1AC
		public unsafe string name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x0003FFF8 File Offset: 0x0003E1F8
		public unsafe bool isMSAAEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_get_isMSAAEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00040048 File Offset: 0x0003E248
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RTHandle(RTHandleSystem owner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RTHandle>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr__ctor_Internal_Void_RTHandleSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x000400AC File Offset: 0x0003E2AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 932583, RefRangeEnd = 932587, XrefRangeStart = 932583, XrefRangeEnd = 932583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator RenderTargetIdentifier(RTHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTargetIdentifier_RTHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00040104 File Offset: 0x0003E304
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 932591, RefRangeEnd = 932594, XrefRangeStart = 932587, XrefRangeEnd = 932591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Texture(RTHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Texture_RTHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00040164 File Offset: 0x0003E364
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 932594, RefRangeEnd = 932596, XrefRangeStart = 932594, XrefRangeEnd = 932594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator RenderTexture(RTHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTexture_RTHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000401C4 File Offset: 0x0003E3C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 932599, RefRangeEnd = 932603, XrefRangeStart = 932596, XrefRangeEnd = 932599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTexture(RenderTexture rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_SetRenderTexture_Internal_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00040220 File Offset: 0x0003E420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932603, XrefRangeEnd = 932606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(Texture tex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_SetTexture_Internal_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0004027C File Offset: 0x0003E47C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 932608, RefRangeEnd = 932609, XrefRangeStart = 932606, XrefRangeEnd = 932608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTexture(RenderTargetIdentifier tex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_SetTexture_Internal_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000402D0 File Offset: 0x0003E4D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 932620, RefRangeEnd = 932621, XrefRangeStart = 932609, XrefRangeEnd = 932620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetInstanceID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_GetInstanceID_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00040320 File Offset: 0x0003E520
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 932632, RefRangeEnd = 932638, XrefRangeStart = 932621, XrefRangeEnd = 932632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00040364 File Offset: 0x0003E564
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 932640, RefRangeEnd = 932648, XrefRangeStart = 932638, XrefRangeEnd = 932640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int GetScaledSize(Vector2Int refSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref refSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x000403C8 File Offset: 0x0003E5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932648, XrefRangeEnd = 932650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int GetScaledSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x00040418 File Offset: 0x0003E618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 932653, RefRangeEnd = 932654, XrefRangeStart = 932650, XrefRangeEnd = 932653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = FastMemoryFlags.SpillTop, bool copyContents = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref residencyFraction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyContents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_SwitchToFastMemory_Public_Void_CommandBuffer_Single_FastMemoryFlags_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x000404AC File Offset: 0x0003E6AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932654, XrefRangeEnd = 932657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = FastMemoryFlags.SpillTop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref residencyFraction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_CopyToFastMemory_Public_Void_CommandBuffer_Single_FastMemoryFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0004052C File Offset: 0x0003E72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932657, XrefRangeEnd = 932659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchOutFastMemory(CommandBuffer cmd, bool copyContents = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyContents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RTHandle.NativeMethodInfoPtr_SwitchOutFastMemory_Public_Void_CommandBuffer_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00040598 File Offset: 0x0003E798
		// Note: this type is marked as 'beforefieldinit'.
		static RTHandle()
		{
			Il2CppClassPointerStore<RTHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "RTHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RTHandle>.NativeClassPtr);
			RTHandle.NativeFieldInfoPtr_m_Owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_Owner");
			RTHandle.NativeFieldInfoPtr_m_RT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_RT");
			RTHandle.NativeFieldInfoPtr_m_ExternalTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_ExternalTexture");
			RTHandle.NativeFieldInfoPtr_m_NameID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_NameID");
			RTHandle.NativeFieldInfoPtr_m_EnableMSAA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_EnableMSAA");
			RTHandle.NativeFieldInfoPtr_m_EnableRandomWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_EnableRandomWrite");
			RTHandle.NativeFieldInfoPtr_m_EnableHWDynamicScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_EnableHWDynamicScale");
			RTHandle.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_Name");
			RTHandle.NativeFieldInfoPtr_m_UseCustomHandleScales = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_UseCustomHandleScales");
			RTHandle.NativeFieldInfoPtr_m_CustomHandleProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "m_CustomHandleProperties");
			RTHandle.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "<scaleFactor>k__BackingField");
			RTHandle.NativeFieldInfoPtr_scaleFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "scaleFunc");
			RTHandle.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "<useScaling>k__BackingField");
			RTHandle.NativeFieldInfoPtr_field_Private_Vector2Int_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, "<referenceSize>k__BackingField");
			RTHandle.NativeMethodInfoPtr_SetCustomHandleProperties_Public_Void_byref_RTHandleProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664644);
			RTHandle.NativeMethodInfoPtr_ClearCustomHandleProperties_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664645);
			RTHandle.NativeMethodInfoPtr_get_scaleFactor_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664646);
			RTHandle.NativeMethodInfoPtr_set_scaleFactor_Internal_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664647);
			RTHandle.NativeMethodInfoPtr_get_useScaling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664648);
			RTHandle.NativeMethodInfoPtr_set_useScaling_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664649);
			RTHandle.NativeMethodInfoPtr_get_referenceSize_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664650);
			RTHandle.NativeMethodInfoPtr_set_referenceSize_Internal_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664651);
			RTHandle.NativeMethodInfoPtr_get_rtHandleProperties_Public_get_RTHandleProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664652);
			RTHandle.NativeMethodInfoPtr_get_rt_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664653);
			RTHandle.NativeMethodInfoPtr_get_nameID_Public_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664654);
			RTHandle.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664655);
			RTHandle.NativeMethodInfoPtr_get_isMSAAEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664656);
			RTHandle.NativeMethodInfoPtr__ctor_Internal_Void_RTHandleSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664657);
			RTHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTargetIdentifier_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664658);
			RTHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Texture_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664659);
			RTHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTexture_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664660);
			RTHandle.NativeMethodInfoPtr_SetRenderTexture_Internal_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664661);
			RTHandle.NativeMethodInfoPtr_SetTexture_Internal_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664662);
			RTHandle.NativeMethodInfoPtr_SetTexture_Internal_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664663);
			RTHandle.NativeMethodInfoPtr_GetInstanceID_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664664);
			RTHandle.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664665);
			RTHandle.NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664666);
			RTHandle.NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664667);
			RTHandle.NativeMethodInfoPtr_SwitchToFastMemory_Public_Void_CommandBuffer_Single_FastMemoryFlags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664668);
			RTHandle.NativeMethodInfoPtr_CopyToFastMemory_Public_Void_CommandBuffer_Single_FastMemoryFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664669);
			RTHandle.NativeMethodInfoPtr_SwitchOutFastMemory_Public_Void_CommandBuffer_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RTHandle>.NativeClassPtr, 100664670);
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RTHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x000408FC File Offset: 0x0003EAFC
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00040930 File Offset: 0x0003EB30
		public unsafe RTHandleSystem m_Owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_Owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandleSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_Owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00040958 File Offset: 0x0003EB58
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x0004098C File Offset: 0x0003EB8C
		public unsafe RenderTexture m_RT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_RT);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_RT), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x000409B4 File Offset: 0x0003EBB4
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x000409E8 File Offset: 0x0003EBE8
		public unsafe Texture m_ExternalTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_ExternalTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_ExternalTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00040A10 File Offset: 0x0003EC10
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x00040A38 File Offset: 0x0003EC38
		public unsafe RenderTargetIdentifier m_NameID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_NameID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_NameID)) = value;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00040A5C File Offset: 0x0003EC5C
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x00040A84 File Offset: 0x0003EC84
		public unsafe bool m_EnableMSAA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_EnableMSAA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_EnableMSAA)) = value;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00040AA8 File Offset: 0x0003ECA8
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x00040AD0 File Offset: 0x0003ECD0
		public unsafe bool m_EnableRandomWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_EnableRandomWrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_EnableRandomWrite)) = value;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x00040AF4 File Offset: 0x0003ECF4
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x00040B1C File Offset: 0x0003ED1C
		public unsafe bool m_EnableHWDynamicScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_EnableHWDynamicScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_EnableHWDynamicScale)) = value;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00040B40 File Offset: 0x0003ED40
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00040B69 File Offset: 0x0003ED69
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00040B90 File Offset: 0x0003ED90
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x00040BB8 File Offset: 0x0003EDB8
		public unsafe bool m_UseCustomHandleScales
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_UseCustomHandleScales);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_UseCustomHandleScales)) = value;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00040BDC File Offset: 0x0003EDDC
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x00040C04 File Offset: 0x0003EE04
		public unsafe RTHandleProperties m_CustomHandleProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_CustomHandleProperties);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_m_CustomHandleProperties)) = value;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00040C28 File Offset: 0x0003EE28
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00040C50 File Offset: 0x0003EE50
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00040C74 File Offset: 0x0003EE74
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x00040CA8 File Offset: 0x0003EEA8
		public unsafe ScaleFunc scaleFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_scaleFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScaleFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_scaleFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00040CD0 File Offset: 0x0003EED0
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x00040CF8 File Offset: 0x0003EEF8
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00040D1C File Offset: 0x0003EF1C
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x00040D44 File Offset: 0x0003EF44
		public unsafe Vector2Int field_Private_Vector2Int_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_field_Private_Vector2Int_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RTHandle.NativeFieldInfoPtr_field_Private_Vector2Int_0)) = value;
			}
		}

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeFieldInfoPtr_m_Owner;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeFieldInfoPtr_m_RT;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeFieldInfoPtr_m_ExternalTexture;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeFieldInfoPtr_m_NameID;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableMSAA;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableRandomWrite;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableHWDynamicScale;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeFieldInfoPtr_m_UseCustomHandleScales;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomHandleProperties;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeFieldInfoPtr_scaleFunc;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2Int_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_SetCustomHandleProperties_Public_Void_byref_RTHandleProperties_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_ClearCustomHandleProperties_Public_Void_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_get_scaleFactor_Public_get_Vector2_0;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeMethodInfoPtr_set_scaleFactor_Internal_set_Void_Vector2_0;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeMethodInfoPtr_get_useScaling_Public_get_Boolean_0;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeMethodInfoPtr_set_useScaling_Internal_set_Void_Boolean_0;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeMethodInfoPtr_get_referenceSize_Public_get_Vector2Int_0;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeMethodInfoPtr_set_referenceSize_Internal_set_Void_Vector2Int_0;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeMethodInfoPtr_get_rtHandleProperties_Public_get_RTHandleProperties_0;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeMethodInfoPtr_get_rt_Public_get_RenderTexture_0;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeMethodInfoPtr_get_nameID_Public_get_RenderTargetIdentifier_0;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeMethodInfoPtr_get_isMSAAEnabled_Public_get_Boolean_0;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RTHandleSystem_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTargetIdentifier_RTHandle_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Texture_RTHandle_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_RenderTexture_RTHandle_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTexture_Internal_Void_RenderTexture_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Internal_Void_Texture_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_SetTexture_Internal_Void_RenderTargetIdentifier_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_GetInstanceID_Public_Int32_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_Vector2Int_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToFastMemory_Public_Void_CommandBuffer_Single_FastMemoryFlags_Boolean_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_CopyToFastMemory_Public_Void_CommandBuffer_Single_FastMemoryFlags_0;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeMethodInfoPtr_SwitchOutFastMemory_Public_Void_CommandBuffer_Boolean_0;
	}
}
