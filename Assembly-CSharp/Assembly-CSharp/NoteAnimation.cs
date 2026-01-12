using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using MakeIt.Random;
using UnityEngine;

// Token: 0x02000458 RID: 1112
public class NoteAnimation : MonoBehaviour
{
	// Token: 0x0600CA1C RID: 51740 RVA: 0x0042E03C File Offset: 0x0042C23C
	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 477423, RefRangeEnd = 477442, XrefRangeStart = 477368, XrefRangeEnd = 477423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveAllChildren(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_RemoveAllChildren_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA1D RID: 51741 RVA: 0x0042E098 File Offset: 0x0042C298
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477442, XrefRangeEnd = 477472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_Note_PDM_0(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA1E RID: 51742 RVA: 0x0042E10C File Offset: 0x0042C30C
	[CallerCount(0)]
	public unsafe float Method_Public_Single_Single_PDM_0(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA1F RID: 51743 RVA: 0x0042E170 File Offset: 0x0042C370
	[CallerCount(48)]
	[CachedScanResults(RefRangeStart = 477477, RefRangeEnd = 477525, XrefRangeStart = 477472, XrefRangeEnd = 477477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator CreateNoteSprites()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CreateNoteSprites_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600CA20 RID: 51744 RVA: 0x0042E1C8 File Offset: 0x0042C3C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477525, XrefRangeEnd = 477526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetUVRand()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetUVRand_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA21 RID: 51745 RVA: 0x0042E218 File Offset: 0x0042C418
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 477533, RefRangeEnd = 477537, XrefRangeStart = 477526, XrefRangeEnd = 477533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetSmallDrawWidth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetSmallDrawWidth_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA22 RID: 51746 RVA: 0x0042E268 File Offset: 0x0042C468
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 477554, RefRangeEnd = 477555, XrefRangeStart = 477537, XrefRangeEnd = 477554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Note_Sprite_Texture2D_PDM_0(Note param_1, Sprite param_2, Texture2D param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_Sprite_Texture2D_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA23 RID: 51747 RVA: 0x0042E2F4 File Offset: 0x0042C4F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477555, XrefRangeEnd = 477558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetNoteTraceOpacity(Note param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetNoteTraceOpacity_Public_Single_Note_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA24 RID: 51748 RVA: 0x0042E370 File Offset: 0x0042C570
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 477697, RefRangeEnd = 477704, XrefRangeStart = 477558, XrefRangeEnd = 477697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateNoteSpriteRenderers(GameObject param_1, Note param_2, bool param_3 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_UpdateNoteSpriteRenderers_Public_Void_GameObject_Note_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA25 RID: 51749 RVA: 0x0042E3F4 File Offset: 0x0042C5F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477704, XrefRangeEnd = 477707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetLabelColor(int param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetLabelColor_Public_Color_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA26 RID: 51750 RVA: 0x0042E46C File Offset: 0x0042C66C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477707, XrefRangeEnd = 477715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NoteAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA27 RID: 51751 RVA: 0x0042E4B8 File Offset: 0x0042C6B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477715, XrefRangeEnd = 477738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Note_PDM_0(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA28 RID: 51752 RVA: 0x0042E52C File Offset: 0x0042C72C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 477781, RefRangeEnd = 477786, XrefRangeStart = 477738, XrefRangeEnd = 477781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA29 RID: 51753 RVA: 0x0042E570 File Offset: 0x0042C770
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 477803, RefRangeEnd = 477805, XrefRangeStart = 477786, XrefRangeEnd = 477803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteGlowSprite(Note param_1, Sprite param_2, Texture2D param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteGlowSprite_Public_Void_Note_Sprite_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA2A RID: 51754 RVA: 0x0042E5FC File Offset: 0x0042C7FC
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 477821, RefRangeEnd = 477827, XrefRangeStart = 477805, XrefRangeEnd = 477821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_0(GameObject param_1, float param_2, float param_3, float param_4, float param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA2B RID: 51755 RVA: 0x0042E6A4 File Offset: 0x0042C8A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477827, XrefRangeEnd = 477834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA2C RID: 51756 RVA: 0x0042E6F4 File Offset: 0x0042C8F4
	[CallerCount(0)]
	public unsafe float Method_Public_Single_Single_PDM_1(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA2D RID: 51757 RVA: 0x0042E758 File Offset: 0x0042C958
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477834, XrefRangeEnd = 477837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Int32_Single_PDM_0(int param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA2E RID: 51758 RVA: 0x0042E7D0 File Offset: 0x0042C9D0
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 477875, RefRangeEnd = 477880, XrefRangeStart = 477837, XrefRangeEnd = 477875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteDrawWidthHeight(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteDrawWidthHeight_Public_Void_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA2F RID: 51759 RVA: 0x0042E82C File Offset: 0x0042CA2C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 477924, RefRangeEnd = 477929, XrefRangeStart = 477880, XrefRangeEnd = 477924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNotePositionVariables(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNotePositionVariables_Public_Void_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA30 RID: 51760 RVA: 0x0042E888 File Offset: 0x0042CA88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477929, XrefRangeEnd = 478019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA31 RID: 51761 RVA: 0x0042E8CC File Offset: 0x0042CACC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478019, XrefRangeEnd = 478052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA32 RID: 51762 RVA: 0x0042E910 File Offset: 0x0042CB10
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 478070, RefRangeEnd = 478074, XrefRangeStart = 478052, XrefRangeEnd = 478070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNotesUVOffset()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNotesUVOffset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA33 RID: 51763 RVA: 0x0042E954 File Offset: 0x0042CB54
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 478107, RefRangeEnd = 478115, XrefRangeStart = 478074, XrefRangeEnd = 478107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateMeshVertices(Mesh param_1, float param_2, float param_3, Il2CppStructArray<Vector3> param_4, bool param_5 = false, bool param_6 = false, Il2CppStructArray<int> param_7 = null, Il2CppStructArray<Vector3> param_8 = null, Il2CppStructArray<Vector4> param_9 = null, Il2CppStructArray<Vector2> param_10 = null, Il2CppStructArray<Vector2> param_11 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_7);
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_8);
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_9);
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_10);
		ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_11);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_UpdateMeshVertices_Public_Void_Mesh_Single_Single_Il2CppStructArray_1_Vector3_Boolean_Boolean_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Vector3_Il2CppStructArray_1_Vector4_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA34 RID: 51764 RVA: 0x0042EA8C File Offset: 0x0042CC8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478115, XrefRangeEnd = 478156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Note_PDM_0(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA35 RID: 51765 RVA: 0x0042EAE8 File Offset: 0x0042CCE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478156, XrefRangeEnd = 478165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Mesh Method_Private_Mesh_Single_Single_PDM_0(float param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
	}

	// Token: 0x0600CA36 RID: 51766 RVA: 0x0042EB64 File Offset: 0x0042CD64
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478165, XrefRangeEnd = 478169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_NoteAnimation_PDM_0(NoteAnimation param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA37 RID: 51767 RVA: 0x0042EBB0 File Offset: 0x0042CDB0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 478185, RefRangeEnd = 478188, XrefRangeStart = 478169, XrefRangeEnd = 478185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA38 RID: 51768 RVA: 0x0042EBF4 File Offset: 0x0042CDF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478188, XrefRangeEnd = 478195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA39 RID: 51769 RVA: 0x0042EC44 File Offset: 0x0042CE44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478195, XrefRangeEnd = 478212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Note_Sprite_Texture2D_PDM_1(Note param_1, Sprite param_2, Texture2D param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_Sprite_Texture2D_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA3A RID: 51770 RVA: 0x0042ECD0 File Offset: 0x0042CED0
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 478245, RefRangeEnd = 478249, XrefRangeStart = 478212, XrefRangeEnd = 478245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddGlowToNote(GameObject param_1, GameObject param_2, Note param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_AddGlowToNote_Public_Void_GameObject_GameObject_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA3B RID: 51771 RVA: 0x0042ED5C File Offset: 0x0042CF5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478249, XrefRangeEnd = 478282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Awake_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA3C RID: 51772 RVA: 0x0042EDA0 File Offset: 0x0042CFA0
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 478296, RefRangeEnd = 478300, XrefRangeStart = 478282, XrefRangeEnd = 478296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA3D RID: 51773 RVA: 0x0042EDE4 File Offset: 0x0042CFE4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 478329, RefRangeEnd = 478331, XrefRangeStart = 478300, XrefRangeEnd = 478329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateNoteSnapshotMesh()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CreateNoteSnapshotMesh_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA3E RID: 51774 RVA: 0x0042EE28 File Offset: 0x0042D028
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478331, XrefRangeEnd = 478333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Color_0(Color param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA3F RID: 51775 RVA: 0x0042EE8C File Offset: 0x0042D08C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA40 RID: 51776 RVA: 0x0042EED0 File Offset: 0x0042D0D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478333, XrefRangeEnd = 478343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA41 RID: 51777 RVA: 0x0042EF14 File Offset: 0x0042D114
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478343, XrefRangeEnd = 478346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Int32_Single_PDM_1(int param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA42 RID: 51778 RVA: 0x0042EF8C File Offset: 0x0042D18C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478346, XrefRangeEnd = 478347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Color32> Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_0(Il2CppStructArray<Color32> param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr3) : null;
	}

	// Token: 0x0600CA43 RID: 51779 RVA: 0x0042F00C File Offset: 0x0042D20C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478347, XrefRangeEnd = 478354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA44 RID: 51780 RVA: 0x0042F070 File Offset: 0x0042D270
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 478430, RefRangeEnd = 478436, XrefRangeStart = 478354, XrefRangeEnd = 478430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_PDM_0(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA45 RID: 51781 RVA: 0x0042F0CC File Offset: 0x0042D2CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 478466, RefRangeEnd = 478467, XrefRangeStart = 478436, XrefRangeEnd = 478466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_Note_PDM_1(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA46 RID: 51782 RVA: 0x0042F140 File Offset: 0x0042D340
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 478490, RefRangeEnd = 478494, XrefRangeStart = 478467, XrefRangeEnd = 478490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetPitchColor(int param_1, float param_2, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetPitchColor_Public_Color_Int32_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA47 RID: 51783 RVA: 0x0042F1C8 File Offset: 0x0042D3C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478494, XrefRangeEnd = 478527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_0(Object2PublicObBKEKObInKGEDInCGInUnique param_1, float param_2, GameObject param_3, float param_4, float param_5, float param_6, float param_7, float param_8)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA48 RID: 51784 RVA: 0x0042F2AC File Offset: 0x0042D4AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478527, XrefRangeEnd = 478530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Note_Single_PDM_0(Note param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Note_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA49 RID: 51785 RVA: 0x0042F328 File Offset: 0x0042D528
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 478538, RefRangeEnd = 478542, XrefRangeStart = 478530, XrefRangeEnd = 478538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBlackKeyDarkness()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetBlackKeyDarkness_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA4A RID: 51786 RVA: 0x0042F36C File Offset: 0x0042D56C
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 478647, RefRangeEnd = 478659, XrefRangeStart = 478542, XrefRangeEnd = 478647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteColor(Note param_1, float param_2 = 1f, float param_3 = 0f, float param_4 = -1f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteColor_Public_Void_Note_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA4B RID: 51787 RVA: 0x0042F400 File Offset: 0x0042D600
	[CallerCount(0)]
	public unsafe float Method_Public_Single_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA4C RID: 51788 RVA: 0x0042F450 File Offset: 0x0042D650
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478659, XrefRangeEnd = 478675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Private_Color_GameObject_PDM_0(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Color_GameObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA4D RID: 51789 RVA: 0x0042F4B8 File Offset: 0x0042D6B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478675, XrefRangeEnd = 478695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Color32> FeatherTexturePixelsOut(Il2CppStructArray<Color32> param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_FeatherTexturePixelsOut_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr3) : null;
	}

	// Token: 0x0600CA4E RID: 51790 RVA: 0x0042F538 File Offset: 0x0042D738
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478695, XrefRangeEnd = 478704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckNoteWidthAgainstMinimum()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CheckNoteWidthAgainstMinimum_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA4F RID: 51791 RVA: 0x0042F57C File Offset: 0x0042D77C
	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 478716, RefRangeEnd = 478726, XrefRangeStart = 478704, XrefRangeEnd = 478716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWhiteKeyWidthFactor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetWhiteKeyWidthFactor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA50 RID: 51792 RVA: 0x0042F5C0 File Offset: 0x0042D7C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478726, XrefRangeEnd = 478730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_PDM_0(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA51 RID: 51793 RVA: 0x0042F614 File Offset: 0x0042D814
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 478745, RefRangeEnd = 478747, XrefRangeStart = 478730, XrefRangeEnd = 478745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateNote(Note param_1, float param_2, float param_3, int param_4 = -1, bool param_5 = true, bool param_6 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_UpdateNote_Public_Void_Note_Single_Single_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA52 RID: 51794 RVA: 0x0042F6CC File Offset: 0x0042D8CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 478757, RefRangeEnd = 478758, XrefRangeStart = 478747, XrefRangeEnd = 478757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAllNotesColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetAllNotesColor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA53 RID: 51795 RVA: 0x0042F710 File Offset: 0x0042D910
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 478785, RefRangeEnd = 478786, XrefRangeStart = 478758, XrefRangeEnd = 478785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Note_PDM_1(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA54 RID: 51796 RVA: 0x0042F784 File Offset: 0x0042D984
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 478844, RefRangeEnd = 478845, XrefRangeStart = 478786, XrefRangeEnd = 478844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_0(Mesh param_1, float param_2, Il2CppStructArray<Vector3> param_3, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA55 RID: 51797 RVA: 0x0042F81C File Offset: 0x0042DA1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478845, XrefRangeEnd = 478847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetSelectionColor(Color param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetSelectionColor_Public_Color_Color_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA56 RID: 51798 RVA: 0x0042F880 File Offset: 0x0042DA80
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 478856, RefRangeEnd = 478859, XrefRangeStart = 478847, XrefRangeEnd = 478856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA57 RID: 51799 RVA: 0x0042F8D0 File Offset: 0x0042DAD0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 478886, RefRangeEnd = 478887, XrefRangeStart = 478859, XrefRangeEnd = 478886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCircleNoteColor(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetCircleNoteColor_Public_Void_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA58 RID: 51800 RVA: 0x0042F92C File Offset: 0x0042DB2C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 478910, RefRangeEnd = 478911, XrefRangeStart = 478887, XrefRangeEnd = 478910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetNoteColor(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetNoteColor_Public_Color_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA59 RID: 51801 RVA: 0x0042F994 File Offset: 0x0042DB94
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA5A RID: 51802 RVA: 0x0042F9E4 File Offset: 0x0042DBE4
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 478922, RefRangeEnd = 478926, XrefRangeStart = 478911, XrefRangeEnd = 478922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool OutlineIsOn()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_OutlineIsOn_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA5B RID: 51803 RVA: 0x0042FA34 File Offset: 0x0042DC34
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 478954, RefRangeEnd = 478958, XrefRangeStart = 478926, XrefRangeEnd = 478954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_GameObject_Note_0(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA5C RID: 51804 RVA: 0x0042FAA8 File Offset: 0x0042DCA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478958, XrefRangeEnd = 478980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA5D RID: 51805 RVA: 0x0042FAEC File Offset: 0x0042DCEC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 478996, RefRangeEnd = 478999, XrefRangeStart = 478980, XrefRangeEnd = 478996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetNotePositionValue(float param_1, bool param_2 = true, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetNotePositionValue_Public_Single_Single_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA5E RID: 51806 RVA: 0x0042FB74 File Offset: 0x0042DD74
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 478999, XrefRangeEnd = 479008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetWhiteKeyPitch(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetWhiteKeyPitch_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA5F RID: 51807 RVA: 0x0042FBD8 File Offset: 0x0042DDD8
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 479014, RefRangeEnd = 479019, XrefRangeStart = 479008, XrefRangeEnd = 479014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCornerRoundness3D(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetCornerRoundness3D_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA60 RID: 51808 RVA: 0x0042FC2C File Offset: 0x0042DE2C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Update_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA61 RID: 51809 RVA: 0x0042FC70 File Offset: 0x0042DE70
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479020, RefRangeEnd = 479022, XrefRangeStart = 479019, XrefRangeEnd = 479020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetOffsetForPitchPositionValue(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetOffsetForPitchPositionValue_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA62 RID: 51810 RVA: 0x0042FCD4 File Offset: 0x0042DED4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479042, RefRangeEnd = 479044, XrefRangeStart = 479022, XrefRangeEnd = 479042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Boolean_Boolean_PDM_0(float param_1, bool param_2 = true, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA63 RID: 51811 RVA: 0x0042FD5C File Offset: 0x0042DF5C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479135, RefRangeEnd = 479137, XrefRangeStart = 479044, XrefRangeEnd = 479135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateGlowMeshes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CreateGlowMeshes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA64 RID: 51812 RVA: 0x0042FDA0 File Offset: 0x0042DFA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479137, XrefRangeEnd = 479139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA65 RID: 51813 RVA: 0x0042FDF0 File Offset: 0x0042DFF0
	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 479141, RefRangeEnd = 479155, XrefRangeStart = 479139, XrefRangeEnd = 479141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float WorldToPixel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_WorldToPixel_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA66 RID: 51814 RVA: 0x0042FE40 File Offset: 0x0042E040
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 479198, RefRangeEnd = 479201, XrefRangeStart = 479155, XrefRangeEnd = 479198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteLabelPosition(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteLabelPosition_Public_Void_GameObject_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA67 RID: 51815 RVA: 0x0042FEB4 File Offset: 0x0042E0B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479201, XrefRangeEnd = 479210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA68 RID: 51816 RVA: 0x0042FF04 File Offset: 0x0042E104
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 479300, RefRangeEnd = 479301, XrefRangeStart = 479210, XrefRangeEnd = 479300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateNoteSnapshotTexture()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CreateNoteSnapshotTexture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA69 RID: 51817 RVA: 0x0042FF48 File Offset: 0x0042E148
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 479360, RefRangeEnd = 479367, XrefRangeStart = 479301, XrefRangeEnd = 479360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReshapeMesh(Mesh param_1, float param_2, Il2CppStructArray<Vector3> param_3, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_ReshapeMesh_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA6A RID: 51818 RVA: 0x0042FFE0 File Offset: 0x0042E1E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479367, XrefRangeEnd = 479368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA6B RID: 51819 RVA: 0x00430030 File Offset: 0x0042E230
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479368, XrefRangeEnd = 479374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_PDM_1(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA6C RID: 51820 RVA: 0x00430084 File Offset: 0x0042E284
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479374, XrefRangeEnd = 479397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Note_PDM_2(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA6D RID: 51821 RVA: 0x004300F8 File Offset: 0x0042E2F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color NoteColorWithDarkness(Color param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_NoteColorWithDarkness_Public_Color_Color_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA6E RID: 51822 RVA: 0x0043015C File Offset: 0x0042E35C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479398, RefRangeEnd = 479400, XrefRangeStart = 479397, XrefRangeEnd = 479398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetNotePositionUnscaled(float param_1, bool param_2 = false, bool param_3 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetNotePositionUnscaled_Public_Single_Single_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA6F RID: 51823 RVA: 0x004301E4 File Offset: 0x0042E3E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479400, XrefRangeEnd = 479429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA70 RID: 51824 RVA: 0x00430228 File Offset: 0x0042E428
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 479456, RefRangeEnd = 479460, XrefRangeStart = 479429, XrefRangeEnd = 479456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateNoteOutline(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_UpdateNoteOutline_Public_Void_GameObject_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA71 RID: 51825 RVA: 0x0043029C File Offset: 0x0042E49C
	[CallerCount(27)]
	[CachedScanResults(RefRangeStart = 479467, RefRangeEnd = 479494, XrefRangeStart = 479460, XrefRangeEnd = 479467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetNotePosition(float param_1, bool param_2 = false, bool param_3 = false, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetNotePosition_Public_Single_Single_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA72 RID: 51826 RVA: 0x00430338 File Offset: 0x0042E538
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479505, RefRangeEnd = 479507, XrefRangeStart = 479494, XrefRangeEnd = 479505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA73 RID: 51827 RVA: 0x00430388 File Offset: 0x0042E588
	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 479549, RefRangeEnd = 479559, XrefRangeStart = 479507, XrefRangeEnd = 479549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update3DNoteSetup()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Update3DNoteSetup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA74 RID: 51828 RVA: 0x004303CC File Offset: 0x0042E5CC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 479578, RefRangeEnd = 479581, XrefRangeStart = 479559, XrefRangeEnd = 479578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveActiveNotesNotInSustain(bool param_1 = true, bool param_2 = false, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_RemoveActiveNotesNotInSustain_Public_Void_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA75 RID: 51829 RVA: 0x00430448 File Offset: 0x0042E648
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479581, XrefRangeEnd = 479582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetSmallestXOnMeshInnerEdge(Il2CppStructArray<Vector3> param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetSmallestXOnMeshInnerEdge_Public_Single_Il2CppStructArray_1_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA76 RID: 51830 RVA: 0x004304C4 File Offset: 0x0042E6C4
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool UseStencilNotes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_UseStencilNotes_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA77 RID: 51831 RVA: 0x00430514 File Offset: 0x0042E714
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479588, RefRangeEnd = 479590, XrefRangeStart = 479582, XrefRangeEnd = 479588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBoxCollider(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_UpdateBoxCollider_Public_Void_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA78 RID: 51832 RVA: 0x00430570 File Offset: 0x0042E770
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479592, RefRangeEnd = 479594, XrefRangeStart = 479590, XrefRangeEnd = 479592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetVelocityColor(float param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetVelocityColor_Public_Color_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA79 RID: 51833 RVA: 0x004305E8 File Offset: 0x0042E7E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479594, XrefRangeEnd = 479610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FeatherTexturePixels(Il2CppStructArray<Color32> param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_FeatherTexturePixels_Public_Void_Il2CppStructArray_1_Color32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA7A RID: 51834 RVA: 0x00430654 File Offset: 0x0042E854
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 479686, RefRangeEnd = 479690, XrefRangeStart = 479610, XrefRangeEnd = 479686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_PDM_1(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA7B RID: 51835 RVA: 0x004306B0 File Offset: 0x0042E8B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479690, XrefRangeEnd = 479723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA7C RID: 51836 RVA: 0x004306F4 File Offset: 0x0042E8F4
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 479724, RefRangeEnd = 479736, XrefRangeStart = 479723, XrefRangeEnd = 479724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetNotePositionForAlign(float param_1, bool param_2 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetNotePositionForAlign_Public_Single_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA7D RID: 51837 RVA: 0x0043076C File Offset: 0x0042E96C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 479790, RefRangeEnd = 479794, XrefRangeStart = 479736, XrefRangeEnd = 479790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DrawMIDITrack(GameObject param_1, float param_2, float param_3, float param_4, float param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_DrawMIDITrack_Public_Void_GameObject_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA7E RID: 51838 RVA: 0x00430814 File Offset: 0x0042EA14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479794, XrefRangeEnd = 479795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_PDM_2(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA7F RID: 51839 RVA: 0x00430878 File Offset: 0x0042EA78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479795, XrefRangeEnd = 479798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Int32_Single_PDM_2(int param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA80 RID: 51840 RVA: 0x004308F0 File Offset: 0x0042EAF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479798, XrefRangeEnd = 479821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Note_PDM_3(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA81 RID: 51841 RVA: 0x00430964 File Offset: 0x0042EB64
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 479821, RefRangeEnd = 479826, XrefRangeStart = 479821, XrefRangeEnd = 479821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float IsBlackKey(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_IsBlackKey_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CA82 RID: 51842 RVA: 0x004309C8 File Offset: 0x0042EBC8
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 479838, RefRangeEnd = 479844, XrefRangeStart = 479826, XrefRangeEnd = 479838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AnimateNotes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_AnimateNotes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA83 RID: 51843 RVA: 0x00430A0C File Offset: 0x0042EC0C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 479853, RefRangeEnd = 479855, XrefRangeStart = 479844, XrefRangeEnd = 479853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Mesh Method_Private_Mesh_Single_Single_0(float param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
	}

	// Token: 0x0600CA84 RID: 51844 RVA: 0x00430A88 File Offset: 0x0042EC88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479855, XrefRangeEnd = 479870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA85 RID: 51845 RVA: 0x00430ACC File Offset: 0x0042ECCC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 479870, XrefRangeEnd = 479935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Mesh Method_Public_Mesh_Rect_Boolean_PDM_0(Rect param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Mesh_Rect_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
	}

	// Token: 0x0600CA86 RID: 51846 RVA: 0x00430B48 File Offset: 0x0042ED48
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 479941, RefRangeEnd = 479942, XrefRangeStart = 479935, XrefRangeEnd = 479941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA87 RID: 51847 RVA: 0x00430B98 File Offset: 0x0042ED98
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 480079, RefRangeEnd = 480084, XrefRangeStart = 479942, XrefRangeEnd = 480079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AnimateNote(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_AnimateNote_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA88 RID: 51848 RVA: 0x00430BF4 File Offset: 0x0042EDF4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 480096, RefRangeEnd = 480099, XrefRangeStart = 480084, XrefRangeEnd = 480096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteBumpScale(Note param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteBumpScale_Public_Void_Note_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA89 RID: 51849 RVA: 0x00430C60 File Offset: 0x0042EE60
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 480111, RefRangeEnd = 480117, XrefRangeStart = 480099, XrefRangeEnd = 480111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetEdgeWidthToUse()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetEdgeWidthToUse_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA8A RID: 51850 RVA: 0x00430CA4 File Offset: 0x0042EEA4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480117, XrefRangeEnd = 480123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_PDM_2(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA8B RID: 51851 RVA: 0x00430CF8 File Offset: 0x0042EEF8
	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 480132, RefRangeEnd = 480145, XrefRangeStart = 480123, XrefRangeEnd = 480132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsCircleNote()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_IsCircleNote_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA8C RID: 51852 RVA: 0x00430D48 File Offset: 0x0042EF48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480145, XrefRangeEnd = 480149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA8D RID: 51853 RVA: 0x00430D8C File Offset: 0x0042EF8C
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA8E RID: 51854 RVA: 0x00430DDC File Offset: 0x0042EFDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480149, XrefRangeEnd = 480158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Mesh Method_Private_Mesh_Single_Single_PDM_1(float param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
	}

	// Token: 0x0600CA8F RID: 51855 RVA: 0x00430E58 File Offset: 0x0042F058
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 480503, RefRangeEnd = 480507, XrefRangeStart = 480158, XrefRangeEnd = 480503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DrawNote(Object2PublicObBKEKObInKGEDInCGInUnique param_1, float param_2, int param_3, int param_4, int param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_DrawNote_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA90 RID: 51856 RVA: 0x00430F00 File Offset: 0x0042F100
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480507, XrefRangeEnd = 480509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NoteAnimation Method_Public_Static_NoteAnimation_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Static_NoteAnimation_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr3) : null;
	}

	// Token: 0x0600CA91 RID: 51857 RVA: 0x00430F48 File Offset: 0x0042F148
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480509, XrefRangeEnd = 480513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_NoteAnimation_PDM_1(NoteAnimation param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA92 RID: 51858 RVA: 0x00430F94 File Offset: 0x0042F194
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480513, XrefRangeEnd = 480546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_1(Object2PublicObBKEKObInKGEDInCGInUnique param_1, float param_2, GameObject param_3, float param_4, float param_5, float param_6, float param_7, float param_8)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA93 RID: 51859 RVA: 0x00431078 File Offset: 0x0042F278
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 480556, RefRangeEnd = 480557, XrefRangeStart = 480546, XrefRangeEnd = 480556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteToNotActive(Note param_1, bool param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteToNotActive_Public_Void_Note_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA94 RID: 51860 RVA: 0x004310E4 File Offset: 0x0042F2E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480557, XrefRangeEnd = 480580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Note_PDM_4(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA95 RID: 51861 RVA: 0x00431158 File Offset: 0x0042F358
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480580, XrefRangeEnd = 480581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Il2CppStructArray_1_Vector3_Single_PDM_0(Il2CppStructArray<Vector3> param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Il2CppStructArray_1_Vector3_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA96 RID: 51862 RVA: 0x004311D4 File Offset: 0x0042F3D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480581, XrefRangeEnd = 480984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Int32_Int32_Int32_PDM_0(Object2PublicObBKEKObInKGEDInCGInUnique param_1, float param_2, int param_3, int param_4, int param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Int32_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA97 RID: 51863 RVA: 0x0043127C File Offset: 0x0042F47C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480984, XrefRangeEnd = 480985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Color32> FeatherTexturePixelEdges(Il2CppStructArray<Color32> param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_FeatherTexturePixelEdges_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr3) : null;
	}

	// Token: 0x0600CA98 RID: 51864 RVA: 0x004312FC File Offset: 0x0042F4FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 480985, XrefRangeEnd = 480987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CA99 RID: 51865 RVA: 0x0043134C File Offset: 0x0042F54C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 481045, RefRangeEnd = 481046, XrefRangeStart = 480987, XrefRangeEnd = 481045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RedrawLiveNote(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_RedrawLiveNote_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA9A RID: 51866 RVA: 0x004313A8 File Offset: 0x0042F5A8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 481069, RefRangeEnd = 481072, XrefRangeStart = 481046, XrefRangeEnd = 481069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DestroyNote(GameObject param_1, Note param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_DestroyNote_Public_Void_GameObject_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA9B RID: 51867 RVA: 0x0043141C File Offset: 0x0042F61C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 481078, RefRangeEnd = 481080, XrefRangeStart = 481072, XrefRangeEnd = 481078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Note_PDM_1(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CA9C RID: 51868 RVA: 0x00431478 File Offset: 0x0042F678
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 481102, RefRangeEnd = 481103, XrefRangeStart = 481080, XrefRangeEnd = 481102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateOutlineMesh()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CreateOutlineMesh_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA9D RID: 51869 RVA: 0x004314BC File Offset: 0x0042F6BC
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 481197, RefRangeEnd = 481205, XrefRangeStart = 481103, XrefRangeEnd = 481197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteUVOffset(Note param_1, bool param_2, bool param_3, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteUVOffset_Public_Void_Note_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CA9E RID: 51870 RVA: 0x00431550 File Offset: 0x0042F750
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 481269, RefRangeEnd = 481270, XrefRangeStart = 481205, XrefRangeEnd = 481269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Mesh Method_Public_Mesh_Rect_Boolean_PDM_1(Rect param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Mesh_Rect_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
	}

	// Token: 0x0600CA9F RID: 51871 RVA: 0x004315CC File Offset: 0x0042F7CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481270, XrefRangeEnd = 481278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CAA0 RID: 51872 RVA: 0x00431630 File Offset: 0x0042F830
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481278, XrefRangeEnd = 481284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAA1 RID: 51873 RVA: 0x00431680 File Offset: 0x0042F880
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 481288, RefRangeEnd = 481293, XrefRangeStart = 481284, XrefRangeEnd = 481288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveAllNotes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_RemoveAllNotes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAA2 RID: 51874 RVA: 0x004316C4 File Offset: 0x0042F8C4
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 481444, RefRangeEnd = 481448, XrefRangeStart = 481293, XrefRangeEnd = 481444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Note_Boolean_PDM_0(GameObject param_1, Note param_2, bool param_3 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAA3 RID: 51875 RVA: 0x00431748 File Offset: 0x0042F948
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 481581, RefRangeEnd = 481582, XrefRangeStart = 481448, XrefRangeEnd = 481581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAA4 RID: 51876 RVA: 0x0043178C File Offset: 0x0042F98C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481582, XrefRangeEnd = 481597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Note_Single_Single_Int32_Boolean_Boolean_PDM_0(Note param_1, float param_2, float param_3, int param_4 = -1, bool param_5 = true, bool param_6 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_Single_Single_Int32_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAA5 RID: 51877 RVA: 0x00431844 File Offset: 0x0042FA44
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 481622, RefRangeEnd = 481623, XrefRangeStart = 481597, XrefRangeEnd = 481622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Int32_Single_Boolean_PDM_0(int param_1, float param_2, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAA6 RID: 51878 RVA: 0x004318CC File Offset: 0x0042FACC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481623, XrefRangeEnd = 481630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetWhiteKeyNoteWidth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetWhiteKeyNoteWidth_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAA7 RID: 51879 RVA: 0x0043191C File Offset: 0x0042FB1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481630, XrefRangeEnd = 481642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAA8 RID: 51880 RVA: 0x00431960 File Offset: 0x0042FB60
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 481651, RefRangeEnd = 481655, XrefRangeStart = 481642, XrefRangeEnd = 481651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetCreateOutlineSprite()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetCreateOutlineSprite_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAA9 RID: 51881 RVA: 0x004319B0 File Offset: 0x0042FBB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481655, XrefRangeEnd = 481683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAAA RID: 51882 RVA: 0x004319F4 File Offset: 0x0042FBF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481683, XrefRangeEnd = 481687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_NoteAnimation_PDM_2(NoteAnimation param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CAAB RID: 51883 RVA: 0x00431A40 File Offset: 0x0042FC40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481687, XrefRangeEnd = 481688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAAC RID: 51884 RVA: 0x00431A90 File Offset: 0x0042FC90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481688, XrefRangeEnd = 481694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetGravitySpeed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetGravitySpeed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAAD RID: 51885 RVA: 0x00431AD4 File Offset: 0x0042FCD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481694, XrefRangeEnd = 481710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Private_Color_GameObject_PDM_1(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Color_GameObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CAAE RID: 51886 RVA: 0x00431B3C File Offset: 0x0042FD3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481710, XrefRangeEnd = 481723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAAF RID: 51887 RVA: 0x00431B80 File Offset: 0x0042FD80
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 481766, RefRangeEnd = 481769, XrefRangeStart = 481723, XrefRangeEnd = 481766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAB0 RID: 51888 RVA: 0x00431BC4 File Offset: 0x0042FDC4
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 481776, RefRangeEnd = 481781, XrefRangeStart = 481769, XrefRangeEnd = 481776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Boolean_Boolean_Boolean_PDM_0(float param_1, bool param_2 = false, bool param_3 = false, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAB1 RID: 51889 RVA: 0x00431C60 File Offset: 0x0042FE60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481781, XrefRangeEnd = 481782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Color32> Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_1(Il2CppStructArray<Color32> param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr3) : null;
	}

	// Token: 0x0600CAB2 RID: 51890 RVA: 0x00431CE0 File Offset: 0x0042FEE0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 481792, RefRangeEnd = 481794, XrefRangeStart = 481782, XrefRangeEnd = 481792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAB3 RID: 51891 RVA: 0x00431D24 File Offset: 0x0042FF24
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 481858, RefRangeEnd = 481867, XrefRangeStart = 481794, XrefRangeEnd = 481858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Mesh CreateRoundedRectMesh(Rect param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CreateRoundedRectMesh_Public_Mesh_Rect_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
	}

	// Token: 0x0600CAB4 RID: 51892 RVA: 0x00431DA0 File Offset: 0x0042FFA0
	[CallerCount(0)]
	public unsafe void Method_Public_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAB5 RID: 51893 RVA: 0x00431DE4 File Offset: 0x0042FFE4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 481868, RefRangeEnd = 481869, XrefRangeStart = 481867, XrefRangeEnd = 481868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Single_Boolean_Boolean_PDM_1(float param_1, bool param_2 = false, bool param_3 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAB6 RID: 51894 RVA: 0x00431E6C File Offset: 0x0043006C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481869, XrefRangeEnd = 481872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Int32_Single_PDM_3(int param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAB7 RID: 51895 RVA: 0x00431EE4 File Offset: 0x004300E4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 481872, RefRangeEnd = 481874, XrefRangeStart = 481872, XrefRangeEnd = 481872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetHorizontalLeftBoundary()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetHorizontalLeftBoundary_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAB8 RID: 51896 RVA: 0x00431F34 File Offset: 0x00430134
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 481874, RefRangeEnd = 481875, XrefRangeStart = 481874, XrefRangeEnd = 481874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteSizeFactor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_SetNoteSizeFactor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAB9 RID: 51897 RVA: 0x00431F78 File Offset: 0x00430178
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 481875, XrefRangeEnd = 481908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DrawNoteForTrack(Object2PublicObBKEKObInKGEDInCGInUnique param_1, float param_2, GameObject param_3, float param_4, float param_5, float param_6, float param_7, float param_8)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_DrawNoteForTrack_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CABA RID: 51898 RVA: 0x0043205C File Offset: 0x0043025C
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 481913, RefRangeEnd = 481916, XrefRangeStart = 481908, XrefRangeEnd = 481913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_Boolean_PDM_0(bool param_1 = true, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600CABB RID: 51899 RVA: 0x004320D8 File Offset: 0x004302D8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 482007, RefRangeEnd = 482008, XrefRangeStart = 481916, XrefRangeEnd = 482007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateOutlineTexture()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CreateOutlineTexture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CABC RID: 51900 RVA: 0x0043211C File Offset: 0x0043031C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482008, XrefRangeEnd = 482028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RestoreSelection(List<Note> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_RestoreSelection_Public_Void_List_1_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CABD RID: 51901 RVA: 0x00432178 File Offset: 0x00430378
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 482044, RefRangeEnd = 482050, XrefRangeStart = 482028, XrefRangeEnd = 482044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeselectAllNotes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_DeselectAllNotes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CABE RID: 51902 RVA: 0x004321BC File Offset: 0x004303BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482050, XrefRangeEnd = 482103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_1(GameObject param_1, float param_2, float param_3, float param_4, float param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CABF RID: 51903 RVA: 0x00432264 File Offset: 0x00430464
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482103, XrefRangeEnd = 482107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckNoteWidthAgainstVariables(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_CheckNoteWidthAgainstVariables_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CAC0 RID: 51904 RVA: 0x004322B8 File Offset: 0x004304B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482107, XrefRangeEnd = 482108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetOffsetRand()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetOffsetRand_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAC1 RID: 51905 RVA: 0x00432308 File Offset: 0x00430508
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 482184, RefRangeEnd = 482191, XrefRangeStart = 482108, XrefRangeEnd = 482184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_GameObject_PDM_2(GameObject param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17002748 RID: 10056
	// (get) Token: 0x0600CAD0 RID: 51920 RVA: 0x004329B0 File Offset: 0x00430BB0
	// (set) Token: 0x0600CAC2 RID: 51906 RVA: 0x00432364 File Offset: 0x00430564
	public unsafe static NoteAnimation prop_NoteAnimation_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482662, XrefRangeEnd = 482664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_get_Instance_Public_Static_get_NoteAnimation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482191, XrefRangeEnd = 482195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_set_Void_NoteAnimation_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600CAC3 RID: 51907 RVA: 0x004323B0 File Offset: 0x004305B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482195, XrefRangeEnd = 482198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Int32_Single_PDM_4(int param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAC4 RID: 51908 RVA: 0x00432428 File Offset: 0x00430628
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482198, XrefRangeEnd = 482200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PixelToWorld()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_PixelToWorld_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAC5 RID: 51909 RVA: 0x00432478 File Offset: 0x00430678
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482200, XrefRangeEnd = 482206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_PDM_2(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600CAC6 RID: 51910 RVA: 0x004324DC File Offset: 0x004306DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482206, XrefRangeEnd = 482296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Start_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAC7 RID: 51911 RVA: 0x00432520 File Offset: 0x00430720
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 482299, RefRangeEnd = 482308, XrefRangeStart = 482296, XrefRangeEnd = 482299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetTextureReflectionOn()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetTextureReflectionOn_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAC8 RID: 51912 RVA: 0x00432570 File Offset: 0x00430770
	[CallerCount(0)]
	public unsafe bool GetSimpleDraw()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_GetSimpleDraw_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CAC9 RID: 51913 RVA: 0x004325C0 File Offset: 0x004307C0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 482330, RefRangeEnd = 482333, XrefRangeStart = 482308, XrefRangeEnd = 482330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color Method_Public_Color_Int32_Single_Boolean_PDM_1(int param_1, float param_2, bool param_3 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600CACA RID: 51914 RVA: 0x00432648 File Offset: 0x00430848
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482333, XrefRangeEnd = 482396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Note_PDM_2(Note param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600CACB RID: 51915 RVA: 0x004326A4 File Offset: 0x004308A4
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 482401, RefRangeEnd = 482406, XrefRangeStart = 482396, XrefRangeEnd = 482401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_Boolean_PDM_1(bool param_1 = true, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600CACC RID: 51916 RVA: 0x00432720 File Offset: 0x00430920
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 482411, RefRangeEnd = 482417, XrefRangeStart = 482406, XrefRangeEnd = 482411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator UpdateNoteDimensions(bool param_1 = true, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_UpdateNoteDimensions_Public_IEnumerator_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600CACD RID: 51917 RVA: 0x0043279C File Offset: 0x0043099C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 482417, XrefRangeEnd = 482566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CACE RID: 51918 RVA: 0x004327E0 File Offset: 0x004309E0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 482624, RefRangeEnd = 482626, XrefRangeStart = 482566, XrefRangeEnd = 482624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_1(Mesh param_1, float param_2, Il2CppStructArray<Vector3> param_3, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CACF RID: 51919 RVA: 0x00432878 File Offset: 0x00430A78
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 482659, RefRangeEnd = 482662, XrefRangeStart = 482626, XrefRangeEnd = 482659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Mesh_Single_Single_Il2CppStructArray_1_Vector3_Boolean_Boolean_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Vector3_Il2CppStructArray_1_Vector4_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Vector2_PDM_0(Mesh param_1, float param_2, float param_3, Il2CppStructArray<Vector3> param_4, bool param_5 = false, bool param_6 = false, Il2CppStructArray<int> param_7 = null, Il2CppStructArray<Vector3> param_8 = null, Il2CppStructArray<Vector4> param_9 = null, Il2CppStructArray<Vector2> param_10 = null, Il2CppStructArray<Vector2> param_11 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_7);
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_8);
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_9);
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_10);
		ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_11);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Single_Il2CppStructArray_1_Vector3_Boolean_Boolean_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Vector3_Il2CppStructArray_1_Vector4_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Vector2_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600CAD1 RID: 51921 RVA: 0x004329F8 File Offset: 0x00430BF8
	// Note: this type is marked as 'beforefieldinit'.
	static NoteAnimation()
	{
		Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NoteAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr);
		NoteAnimation.NativeFieldInfoPtr_field_Private_Static_NoteAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JOHCOGCAEAK");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Static_NoteAnimation_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "<HOLNFGBMPDC>k__BackingField");
		NoteAnimation.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "SceneSingleton");
		NoteAnimation.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "MIDIControl");
		NoteAnimation.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "UIManager");
		NoteAnimation.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "KeyboardAnimation");
		NoteAnimation.NativeFieldInfoPtr_ParticleAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "ParticleAnimation");
		NoteAnimation.NativeFieldInfoPtr_NoteOperations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteOperations");
		NoteAnimation.NativeFieldInfoPtr_engine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "engine");
		NoteAnimation.NativeFieldInfoPtr_notes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "notes");
		NoteAnimation.NativeFieldInfoPtr_noteTraces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "noteTraces");
		NoteAnimation.NativeFieldInfoPtr_noteLabels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "noteLabels");
		NoteAnimation.NativeFieldInfoPtr_noteCornerRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "noteCornerRadius");
		NoteAnimation.NativeFieldInfoPtr_whiteKeyWidthFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "whiteKeyWidthFactor");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "GJJHLNOPLLJ");
		NoteAnimation.NativeFieldInfoPtr_field_Private_GameObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "GLPFBNFMBJA");
		NoteAnimation.NativeFieldInfoPtr_decayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "decayTime");
		NoteAnimation.NativeFieldInfoPtr_noteTraceDecayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "noteTraceDecayTime");
		NoteAnimation.NativeFieldInfoPtr_fadeInLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "fadeInLength");
		NoteAnimation.NativeFieldInfoPtr_fadeLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "fadeLength");
		NoteAnimation.NativeFieldInfoPtr_fadeLengthOriginal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "fadeLengthOriginal");
		NoteAnimation.NativeFieldInfoPtr_traceFadeInLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "traceFadeInLength");
		NoteAnimation.NativeFieldInfoPtr_traceFadeLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "traceFadeLength");
		NoteAnimation.NativeFieldInfoPtr_traceFadeLengthOriginal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "traceFadeLengthOriginal");
		NoteAnimation.NativeFieldInfoPtr_gradientHueRangeLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "gradientHueRangeLength");
		NoteAnimation.NativeFieldInfoPtr_horizontalOffsetFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "horizontalOffsetFactor");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EKLMGNFIOOA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DNNPDPEEAOP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "PIGFJNHEGOI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "PBNNDGBEELD");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "FLCPEAMEPJC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "MCAMPJABMLA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "CLDNBEEDHLL");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "HNEAIHIOIJH");
		NoteAnimation.NativeFieldInfoPtr_SquareTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "SquareTexture");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NCIPNOHHIJF");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LHHKGDEFIJP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "PLLNGLFMMPH");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LONMCGFFNPD");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NNLCJKPNEPI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NLIDKNNDEMA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DEDEODIJIBC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "CMHADKLBIHK");
		NoteAnimation.NativeFieldInfoPtr_field_Private_SnapshotCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EPOOFOPCCCC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_SnapshotCamera_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LBNBKPCBHHP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "KHBBLLOFIFA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DJLPHFJCADN");
		NoteAnimation.NativeFieldInfoPtr_SnapshotMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "SnapshotMaterial");
		NoteAnimation.NativeFieldInfoPtr_UnlitURPMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "UnlitURPMaterial");
		NoteAnimation.NativeFieldInfoPtr_LockedTextureMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LockedTextureMaterial");
		NoteAnimation.NativeFieldInfoPtr_NoteSprite2023Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteSprite2023Material");
		NoteAnimation.NativeFieldInfoPtr_NoteOutline2023Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteOutline2023Material");
		NoteAnimation.NativeFieldInfoPtr_ReflectorLockedMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "ReflectorLockedMaterial");
		NoteAnimation.NativeFieldInfoPtr_OutlineReflectionMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "OutlineReflectionMaterial");
		NoteAnimation.NativeFieldInfoPtr_OutlineSnapshotMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "OutlineSnapshotMaterial");
		NoteAnimation.NativeFieldInfoPtr_objectToSnapshot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "objectToSnapshot");
		NoteAnimation.NativeFieldInfoPtr_backgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "backgroundColor");
		NoteAnimation.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "rotation");
		NoteAnimation.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "scale");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JGHLALNBINI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "KCNBPPIPABE");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "MGENOPNPBEP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JHJMIIBLMEG");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "BLBAMICBDEL");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "AMGLNBAPEHA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "MOEPCHNNIOF");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NDDENLIJICI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "GHJKLDNLCEI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DEEOFDNJAMJ");
		NoteAnimation.NativeFieldInfoPtr_NoteMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteMaterial");
		NoteAnimation.NativeFieldInfoPtr_NoteMaterialSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteMaterialSprite");
		NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteMaterialSpriteStencil");
		NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteMaterialSpriteNormal");
		NoteAnimation.NativeFieldInfoPtr_NoteOutlineMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteOutlineMaterial");
		NoteAnimation.NativeFieldInfoPtr_NoteGlowMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteGlowMaterial");
		NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteMaterialSpriteEditor");
		NoteAnimation.NativeFieldInfoPtr_EditorNotePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EditorNotePrefab");
		NoteAnimation.NativeFieldInfoPtr_TrackUINotePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "TrackUINotePrefab");
		NoteAnimation.NativeFieldInfoPtr_NoteCrystalMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteCrystalMaterial");
		NoteAnimation.NativeFieldInfoPtr_NoteReflectionMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteReflectionMaterial");
		NoteAnimation.NativeFieldInfoPtr_NoteSpecularMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteSpecularMaterial");
		NoteAnimation.NativeFieldInfoPtr_NoteBumpMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteBumpMap");
		NoteAnimation.NativeFieldInfoPtr_NoteReflectionProbe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteReflectionProbe");
		NoteAnimation.NativeFieldInfoPtr_NoteDirectionalLight1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteDirectionalLight1");
		NoteAnimation.NativeFieldInfoPtr_NoteDirectionalLight2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteDirectionalLight2");
		NoteAnimation.NativeFieldInfoPtr_NoteAmbientLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteAmbientLight");
		NoteAnimation.NativeFieldInfoPtr_NoteLabelOpenSansMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteLabelOpenSansMaterial");
		NoteAnimation.NativeFieldInfoPtr_LabelVerdanaMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LabelVerdanaMaterial");
		NoteAnimation.NativeFieldInfoPtr_PlaneMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "PlaneMesh");
		NoteAnimation.NativeFieldInfoPtr_CubeMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "CubeMesh");
		NoteAnimation.NativeFieldInfoPtr_SphereMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "SphereMesh");
		NoteAnimation.NativeFieldInfoPtr_Guides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "Guides");
		NoteAnimation.NativeFieldInfoPtr_propertyBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "propertyBlock");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LPDCLEDIPEO");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "FFOGBADDAKP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NLKOFNMEGGD");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "OIBKKINPHHK");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JNPINJAFDEP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "OGCJMJPMGFO");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "PPHPDPDPPLC");
		NoteAnimation.NativeFieldInfoPtr_NoteSizeFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteSizeFactor");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "PECOBNEICLG");
		NoteAnimation.NativeFieldInfoPtr_NoteSpriteEditorURP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NoteSpriteEditorURP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "BMPIOGAEGPA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "CJMJHNJPOMJ");
		NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DFOPOEMGPNK");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "BODNJIJDMLN");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "BAOJEOMDNDE");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "AMJOIAPBOFN");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EJOMCGDKEKN");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "KJGCPNDDJJG");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "MKLEHGPLGOF");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "OAIBJENLKMG");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "PEFPMADOMHC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JBGAMLKJHAP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DHDLOAOKKBC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "CMEHGPMLICK");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "GLAJAHNCBNA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "MDJONLJOOKC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "OKKGGDBPJHK");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "GGKCEKJBBGC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "IENCOJBJMJN");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EAJCNBLMDHI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "COEGPFOFOHM");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "AMLHBEHHCPP");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NIGDIAAHOCN");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EGKMBEDIKNP");
		NoteAnimation.NativeFieldInfoPtr_SnapshotLight1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "SnapshotLight1");
		NoteAnimation.NativeFieldInfoPtr_SnapshotLight2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "SnapshotLight2");
		NoteAnimation.NativeFieldInfoPtr_field_Private_GameObject_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "BJOLAFBAMJM");
		NoteAnimation.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LFIPDJIMINN");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "BHFOAGFGOLK");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "NHDDGIIPEIH");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "FODNOACCGEI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JIMJAKAKJIN");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "AJDEEPLNFML");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "IAECPJBALIA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JDKGLAKKPBL");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EHBNGEKBDMA");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DGILKBMJNMH");
		NoteAnimation.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "EABPIGBOKGN");
		NoteAnimation.NativeFieldInfoPtr_RoundEdges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "RoundEdges");
		NoteAnimation.NativeFieldInfoPtr_RoundTopLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "RoundTopLeft");
		NoteAnimation.NativeFieldInfoPtr_RoundTopRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "RoundTopRight");
		NoteAnimation.NativeFieldInfoPtr_RoundBottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "RoundBottomLeft");
		NoteAnimation.NativeFieldInfoPtr_RoundBottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "RoundBottomRight");
		NoteAnimation.NativeFieldInfoPtr_UsePercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "UsePercentage");
		NoteAnimation.NativeFieldInfoPtr_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "Scale");
		NoteAnimation.NativeFieldInfoPtr_CornerVertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "CornerVertexCount");
		NoteAnimation.NativeFieldInfoPtr_CreateUV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "CreateUV");
		NoteAnimation.NativeFieldInfoPtr_FlipBackFaceUV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "FlipBackFaceUV");
		NoteAnimation.NativeFieldInfoPtr_DoubleSided = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DoubleSided");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "OIAMMKIKFLI");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "HPCHPCLOBNG");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "JOMJNEIOBOE");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "HHBFMLPNGCC");
		NoteAnimation.NativeFieldInfoPtr_field_Private_Single_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "BOPELAGNDFB");
		NoteAnimation.NativeMethodInfoPtr_RemoveAllChildren_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695458);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695459);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695460);
		NoteAnimation.NativeMethodInfoPtr_CreateNoteSprites_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695461);
		NoteAnimation.NativeMethodInfoPtr_GetUVRand_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695462);
		NoteAnimation.NativeMethodInfoPtr_GetSmallDrawWidth_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695463);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_Sprite_Texture2D_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695464);
		NoteAnimation.NativeMethodInfoPtr_GetNoteTraceOpacity_Public_Single_Note_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695465);
		NoteAnimation.NativeMethodInfoPtr_UpdateNoteSpriteRenderers_Public_Void_GameObject_Note_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695466);
		NoteAnimation.NativeMethodInfoPtr_GetLabelColor_Public_Color_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695467);
		NoteAnimation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695468);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695469);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695470);
		NoteAnimation.NativeMethodInfoPtr_SetNoteGlowSprite_Public_Void_Note_Sprite_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695471);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695472);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695473);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695474);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695475);
		NoteAnimation.NativeMethodInfoPtr_SetNoteDrawWidthHeight_Public_Void_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695476);
		NoteAnimation.NativeMethodInfoPtr_SetNotePositionVariables_Public_Void_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695477);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695478);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695479);
		NoteAnimation.NativeMethodInfoPtr_SetNotesUVOffset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695480);
		NoteAnimation.NativeMethodInfoPtr_UpdateMeshVertices_Public_Void_Mesh_Single_Single_Il2CppStructArray_1_Vector3_Boolean_Boolean_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Vector3_Il2CppStructArray_1_Vector4_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695481);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695482);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695483);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695484);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695485);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695486);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_Sprite_Texture2D_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695487);
		NoteAnimation.NativeMethodInfoPtr_AddGlowToNote_Public_Void_GameObject_GameObject_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695488);
		NoteAnimation.NativeMethodInfoPtr_Awake_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695489);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695490);
		NoteAnimation.NativeMethodInfoPtr_CreateNoteSnapshotMesh_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695491);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695492);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695493);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695494);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695495);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695496);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695497);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695498);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695499);
		NoteAnimation.NativeMethodInfoPtr_GetPitchColor_Public_Color_Int32_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695500);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695501);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Note_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695502);
		NoteAnimation.NativeMethodInfoPtr_SetBlackKeyDarkness_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695503);
		NoteAnimation.NativeMethodInfoPtr_SetNoteColor_Public_Void_Note_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695504);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695505);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Color_GameObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695506);
		NoteAnimation.NativeMethodInfoPtr_FeatherTexturePixelsOut_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695507);
		NoteAnimation.NativeMethodInfoPtr_CheckNoteWidthAgainstMinimum_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695508);
		NoteAnimation.NativeMethodInfoPtr_SetWhiteKeyWidthFactor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695509);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695510);
		NoteAnimation.NativeMethodInfoPtr_UpdateNote_Public_Void_Note_Single_Single_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695511);
		NoteAnimation.NativeMethodInfoPtr_SetAllNotesColor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695512);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695513);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695514);
		NoteAnimation.NativeMethodInfoPtr_GetSelectionColor_Public_Color_Color_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695515);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695516);
		NoteAnimation.NativeMethodInfoPtr_SetCircleNoteColor_Public_Void_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695517);
		NoteAnimation.NativeMethodInfoPtr_GetNoteColor_Public_Color_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695518);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695519);
		NoteAnimation.NativeMethodInfoPtr_OutlineIsOn_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695520);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695521);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695522);
		NoteAnimation.NativeMethodInfoPtr_GetNotePositionValue_Public_Single_Single_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695523);
		NoteAnimation.NativeMethodInfoPtr_GetWhiteKeyPitch_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695524);
		NoteAnimation.NativeMethodInfoPtr_SetCornerRoundness3D_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695525);
		NoteAnimation.NativeMethodInfoPtr_Update_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695526);
		NoteAnimation.NativeMethodInfoPtr_GetOffsetForPitchPositionValue_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695527);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695528);
		NoteAnimation.NativeMethodInfoPtr_CreateGlowMeshes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695529);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695530);
		NoteAnimation.NativeMethodInfoPtr_WorldToPixel_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695531);
		NoteAnimation.NativeMethodInfoPtr_SetNoteLabelPosition_Public_Void_GameObject_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695532);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695533);
		NoteAnimation.NativeMethodInfoPtr_CreateNoteSnapshotTexture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695534);
		NoteAnimation.NativeMethodInfoPtr_ReshapeMesh_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695535);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695536);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695537);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695538);
		NoteAnimation.NativeMethodInfoPtr_NoteColorWithDarkness_Public_Color_Color_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695539);
		NoteAnimation.NativeMethodInfoPtr_GetNotePositionUnscaled_Public_Single_Single_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695540);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695541);
		NoteAnimation.NativeMethodInfoPtr_UpdateNoteOutline_Public_Void_GameObject_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695542);
		NoteAnimation.NativeMethodInfoPtr_GetNotePosition_Public_Single_Single_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695543);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695544);
		NoteAnimation.NativeMethodInfoPtr_Update3DNoteSetup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695545);
		NoteAnimation.NativeMethodInfoPtr_RemoveActiveNotesNotInSustain_Public_Void_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695546);
		NoteAnimation.NativeMethodInfoPtr_GetSmallestXOnMeshInnerEdge_Public_Single_Il2CppStructArray_1_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695547);
		NoteAnimation.NativeMethodInfoPtr_UseStencilNotes_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695548);
		NoteAnimation.NativeMethodInfoPtr_UpdateBoxCollider_Public_Void_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695549);
		NoteAnimation.NativeMethodInfoPtr_GetVelocityColor_Public_Color_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695550);
		NoteAnimation.NativeMethodInfoPtr_FeatherTexturePixels_Public_Void_Il2CppStructArray_1_Color32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695551);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695552);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695553);
		NoteAnimation.NativeMethodInfoPtr_GetNotePositionForAlign_Public_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695554);
		NoteAnimation.NativeMethodInfoPtr_DrawMIDITrack_Public_Void_GameObject_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695555);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695556);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695557);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695558);
		NoteAnimation.NativeMethodInfoPtr_IsBlackKey_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695559);
		NoteAnimation.NativeMethodInfoPtr_AnimateNotes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695560);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695561);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695562);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Mesh_Rect_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695563);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695564);
		NoteAnimation.NativeMethodInfoPtr_AnimateNote_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695565);
		NoteAnimation.NativeMethodInfoPtr_SetNoteBumpScale_Public_Void_Note_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695566);
		NoteAnimation.NativeMethodInfoPtr_SetEdgeWidthToUse_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695567);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695568);
		NoteAnimation.NativeMethodInfoPtr_IsCircleNote_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695569);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695570);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695571);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695572);
		NoteAnimation.NativeMethodInfoPtr_DrawNote_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695573);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Static_NoteAnimation_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695574);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695575);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695576);
		NoteAnimation.NativeMethodInfoPtr_SetNoteToNotActive_Public_Void_Note_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695577);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695578);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Il2CppStructArray_1_Vector3_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695579);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Int32_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695580);
		NoteAnimation.NativeMethodInfoPtr_FeatherTexturePixelEdges_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695581);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695582);
		NoteAnimation.NativeMethodInfoPtr_RedrawLiveNote_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695583);
		NoteAnimation.NativeMethodInfoPtr_DestroyNote_Public_Void_GameObject_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695584);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695585);
		NoteAnimation.NativeMethodInfoPtr_CreateOutlineMesh_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695586);
		NoteAnimation.NativeMethodInfoPtr_SetNoteUVOffset_Public_Void_Note_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695587);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Mesh_Rect_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695588);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695589);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695590);
		NoteAnimation.NativeMethodInfoPtr_RemoveAllNotes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695591);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695592);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695593);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_Single_Single_Int32_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695594);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695595);
		NoteAnimation.NativeMethodInfoPtr_GetWhiteKeyNoteWidth_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695596);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695597);
		NoteAnimation.NativeMethodInfoPtr_GetCreateOutlineSprite_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695598);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695599);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695600);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695601);
		NoteAnimation.NativeMethodInfoPtr_SetGravitySpeed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695602);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Color_GameObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695603);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695604);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695605);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695606);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695607);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695608);
		NoteAnimation.NativeMethodInfoPtr_CreateRoundedRectMesh_Public_Mesh_Rect_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695609);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695610);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695611);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695612);
		NoteAnimation.NativeMethodInfoPtr_GetHorizontalLeftBoundary_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695613);
		NoteAnimation.NativeMethodInfoPtr_SetNoteSizeFactor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695614);
		NoteAnimation.NativeMethodInfoPtr_DrawNoteForTrack_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695615);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695616);
		NoteAnimation.NativeMethodInfoPtr_CreateOutlineTexture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695617);
		NoteAnimation.NativeMethodInfoPtr_RestoreSelection_Public_Void_List_1_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695618);
		NoteAnimation.NativeMethodInfoPtr_DeselectAllNotes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695619);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695620);
		NoteAnimation.NativeMethodInfoPtr_CheckNoteWidthAgainstVariables_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695621);
		NoteAnimation.NativeMethodInfoPtr_GetOffsetRand_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695622);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695623);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Static_set_Void_NoteAnimation_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695624);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695625);
		NoteAnimation.NativeMethodInfoPtr_PixelToWorld_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695626);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695627);
		NoteAnimation.NativeMethodInfoPtr_Start_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695628);
		NoteAnimation.NativeMethodInfoPtr_GetTextureReflectionOn_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695629);
		NoteAnimation.NativeMethodInfoPtr_GetSimpleDraw_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695630);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Color_Int32_Single_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695631);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Note_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695632);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695633);
		NoteAnimation.NativeMethodInfoPtr_UpdateNoteDimensions_Public_IEnumerator_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695634);
		NoteAnimation.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695635);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695636);
		NoteAnimation.NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Single_Il2CppStructArray_1_Vector3_Boolean_Boolean_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Vector3_Il2CppStructArray_1_Vector4_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Vector2_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695637);
		NoteAnimation.NativeMethodInfoPtr_get_Instance_Public_Static_get_NoteAnimation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, 100695638);
	}

	// Token: 0x0600CAD2 RID: 51922 RVA: 0x000057FC File Offset: 0x000039FC
	public NoteAnimation(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170026AB RID: 9899
	// (get) Token: 0x0600CAD3 RID: 51923 RVA: 0x00434490 File Offset: 0x00432690
	// (set) Token: 0x0600CAD4 RID: 51924 RVA: 0x004344BB File Offset: 0x004326BB
	public unsafe static NoteAnimation field_Private_Static_NoteAnimation_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(NoteAnimation.NativeFieldInfoPtr_field_Private_Static_NoteAnimation_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NoteAnimation.NativeFieldInfoPtr_field_Private_Static_NoteAnimation_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026AC RID: 9900
	// (get) Token: 0x0600CAD5 RID: 51925 RVA: 0x004344D0 File Offset: 0x004326D0
	// (set) Token: 0x0600CAD6 RID: 51926 RVA: 0x004344FB File Offset: 0x004326FB
	public unsafe static NoteAnimation field_Private_Static_NoteAnimation_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(NoteAnimation.NativeFieldInfoPtr_field_Private_Static_NoteAnimation_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NoteAnimation.NativeFieldInfoPtr_field_Private_Static_NoteAnimation_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026AD RID: 9901
	// (get) Token: 0x0600CAD7 RID: 51927 RVA: 0x00434510 File Offset: 0x00432710
	// (set) Token: 0x0600CAD8 RID: 51928 RVA: 0x00434544 File Offset: 0x00432744
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026AE RID: 9902
	// (get) Token: 0x0600CAD9 RID: 51929 RVA: 0x0043456C File Offset: 0x0043276C
	// (set) Token: 0x0600CADA RID: 51930 RVA: 0x004345A0 File Offset: 0x004327A0
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026AF RID: 9903
	// (get) Token: 0x0600CADB RID: 51931 RVA: 0x004345C8 File Offset: 0x004327C8
	// (set) Token: 0x0600CADC RID: 51932 RVA: 0x004345FC File Offset: 0x004327FC
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B0 RID: 9904
	// (get) Token: 0x0600CADD RID: 51933 RVA: 0x00434624 File Offset: 0x00432824
	// (set) Token: 0x0600CADE RID: 51934 RVA: 0x00434658 File Offset: 0x00432858
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B1 RID: 9905
	// (get) Token: 0x0600CADF RID: 51935 RVA: 0x00434680 File Offset: 0x00432880
	// (set) Token: 0x0600CAE0 RID: 51936 RVA: 0x004346B4 File Offset: 0x004328B4
	public unsafe ParticleAnimation ParticleAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_ParticleAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_ParticleAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B2 RID: 9906
	// (get) Token: 0x0600CAE1 RID: 51937 RVA: 0x004346DC File Offset: 0x004328DC
	// (set) Token: 0x0600CAE2 RID: 51938 RVA: 0x00434710 File Offset: 0x00432910
	public unsafe NoteOperations NoteOperations
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteOperations);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteOperations>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteOperations), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B3 RID: 9907
	// (get) Token: 0x0600CAE3 RID: 51939 RVA: 0x00434738 File Offset: 0x00432938
	// (set) Token: 0x0600CAE4 RID: 51940 RVA: 0x0043476C File Offset: 0x0043296C
	public unsafe GameObject engine
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_engine);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_engine), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B4 RID: 9908
	// (get) Token: 0x0600CAE5 RID: 51941 RVA: 0x00434794 File Offset: 0x00432994
	// (set) Token: 0x0600CAE6 RID: 51942 RVA: 0x004347C8 File Offset: 0x004329C8
	public unsafe GameObject notes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_notes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_notes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B5 RID: 9909
	// (get) Token: 0x0600CAE7 RID: 51943 RVA: 0x004347F0 File Offset: 0x004329F0
	// (set) Token: 0x0600CAE8 RID: 51944 RVA: 0x00434824 File Offset: 0x00432A24
	public unsafe GameObject noteTraces
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteTraces);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteTraces), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B6 RID: 9910
	// (get) Token: 0x0600CAE9 RID: 51945 RVA: 0x0043484C File Offset: 0x00432A4C
	// (set) Token: 0x0600CAEA RID: 51946 RVA: 0x00434880 File Offset: 0x00432A80
	public unsafe GameObject noteLabels
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteLabels);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteLabels), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026B7 RID: 9911
	// (get) Token: 0x0600CAEB RID: 51947 RVA: 0x004348A8 File Offset: 0x00432AA8
	// (set) Token: 0x0600CAEC RID: 51948 RVA: 0x004348D0 File Offset: 0x00432AD0
	public unsafe float noteCornerRadius
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteCornerRadius);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteCornerRadius)) = value;
		}
	}

	// Token: 0x170026B8 RID: 9912
	// (get) Token: 0x0600CAED RID: 51949 RVA: 0x004348F4 File Offset: 0x00432AF4
	// (set) Token: 0x0600CAEE RID: 51950 RVA: 0x0043491C File Offset: 0x00432B1C
	public unsafe float whiteKeyWidthFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_whiteKeyWidthFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_whiteKeyWidthFactor)) = value;
		}
	}

	// Token: 0x170026B9 RID: 9913
	// (get) Token: 0x0600CAEF RID: 51951 RVA: 0x00434940 File Offset: 0x00432B40
	// (set) Token: 0x0600CAF0 RID: 51952 RVA: 0x00434974 File Offset: 0x00432B74
	public unsafe Il2CppReferenceArray<Mesh> field_Private_Il2CppReferenceArray_1_Mesh_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Mesh>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026BA RID: 9914
	// (get) Token: 0x0600CAF1 RID: 51953 RVA: 0x0043499C File Offset: 0x00432B9C
	// (set) Token: 0x0600CAF2 RID: 51954 RVA: 0x004349D0 File Offset: 0x00432BD0
	public unsafe GameObject field_Private_GameObject_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_GameObject_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_GameObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026BB RID: 9915
	// (get) Token: 0x0600CAF3 RID: 51955 RVA: 0x004349F8 File Offset: 0x00432BF8
	// (set) Token: 0x0600CAF4 RID: 51956 RVA: 0x00434A20 File Offset: 0x00432C20
	public unsafe float decayTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_decayTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_decayTime)) = value;
		}
	}

	// Token: 0x170026BC RID: 9916
	// (get) Token: 0x0600CAF5 RID: 51957 RVA: 0x00434A44 File Offset: 0x00432C44
	// (set) Token: 0x0600CAF6 RID: 51958 RVA: 0x00434A6C File Offset: 0x00432C6C
	public unsafe float noteTraceDecayTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteTraceDecayTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_noteTraceDecayTime)) = value;
		}
	}

	// Token: 0x170026BD RID: 9917
	// (get) Token: 0x0600CAF7 RID: 51959 RVA: 0x00434A90 File Offset: 0x00432C90
	// (set) Token: 0x0600CAF8 RID: 51960 RVA: 0x00434AB8 File Offset: 0x00432CB8
	public unsafe float fadeInLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_fadeInLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_fadeInLength)) = value;
		}
	}

	// Token: 0x170026BE RID: 9918
	// (get) Token: 0x0600CAF9 RID: 51961 RVA: 0x00434ADC File Offset: 0x00432CDC
	// (set) Token: 0x0600CAFA RID: 51962 RVA: 0x00434B04 File Offset: 0x00432D04
	public unsafe float fadeLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_fadeLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_fadeLength)) = value;
		}
	}

	// Token: 0x170026BF RID: 9919
	// (get) Token: 0x0600CAFB RID: 51963 RVA: 0x00434B28 File Offset: 0x00432D28
	// (set) Token: 0x0600CAFC RID: 51964 RVA: 0x00434B50 File Offset: 0x00432D50
	public unsafe float fadeLengthOriginal
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_fadeLengthOriginal);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_fadeLengthOriginal)) = value;
		}
	}

	// Token: 0x170026C0 RID: 9920
	// (get) Token: 0x0600CAFD RID: 51965 RVA: 0x00434B74 File Offset: 0x00432D74
	// (set) Token: 0x0600CAFE RID: 51966 RVA: 0x00434B9C File Offset: 0x00432D9C
	public unsafe float traceFadeInLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_traceFadeInLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_traceFadeInLength)) = value;
		}
	}

	// Token: 0x170026C1 RID: 9921
	// (get) Token: 0x0600CAFF RID: 51967 RVA: 0x00434BC0 File Offset: 0x00432DC0
	// (set) Token: 0x0600CB00 RID: 51968 RVA: 0x00434BE8 File Offset: 0x00432DE8
	public unsafe float traceFadeLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_traceFadeLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_traceFadeLength)) = value;
		}
	}

	// Token: 0x170026C2 RID: 9922
	// (get) Token: 0x0600CB01 RID: 51969 RVA: 0x00434C0C File Offset: 0x00432E0C
	// (set) Token: 0x0600CB02 RID: 51970 RVA: 0x00434C34 File Offset: 0x00432E34
	public unsafe float traceFadeLengthOriginal
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_traceFadeLengthOriginal);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_traceFadeLengthOriginal)) = value;
		}
	}

	// Token: 0x170026C3 RID: 9923
	// (get) Token: 0x0600CB03 RID: 51971 RVA: 0x00434C58 File Offset: 0x00432E58
	// (set) Token: 0x0600CB04 RID: 51972 RVA: 0x00434C80 File Offset: 0x00432E80
	public unsafe float gradientHueRangeLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_gradientHueRangeLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_gradientHueRangeLength)) = value;
		}
	}

	// Token: 0x170026C4 RID: 9924
	// (get) Token: 0x0600CB05 RID: 51973 RVA: 0x00434CA4 File Offset: 0x00432EA4
	// (set) Token: 0x0600CB06 RID: 51974 RVA: 0x00434CCC File Offset: 0x00432ECC
	public unsafe float horizontalOffsetFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_horizontalOffsetFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_horizontalOffsetFactor)) = value;
		}
	}

	// Token: 0x170026C5 RID: 9925
	// (get) Token: 0x0600CB07 RID: 51975 RVA: 0x00434CF0 File Offset: 0x00432EF0
	// (set) Token: 0x0600CB08 RID: 51976 RVA: 0x00434D24 File Offset: 0x00432F24
	public unsafe Sprite field_Private_Sprite_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026C6 RID: 9926
	// (get) Token: 0x0600CB09 RID: 51977 RVA: 0x00434D4C File Offset: 0x00432F4C
	// (set) Token: 0x0600CB0A RID: 51978 RVA: 0x00434D80 File Offset: 0x00432F80
	public unsafe Sprite field_Private_Sprite_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026C7 RID: 9927
	// (get) Token: 0x0600CB0B RID: 51979 RVA: 0x00434DA8 File Offset: 0x00432FA8
	// (set) Token: 0x0600CB0C RID: 51980 RVA: 0x00434DDC File Offset: 0x00432FDC
	public unsafe Sprite field_Private_Sprite_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026C8 RID: 9928
	// (get) Token: 0x0600CB0D RID: 51981 RVA: 0x00434E04 File Offset: 0x00433004
	// (set) Token: 0x0600CB0E RID: 51982 RVA: 0x00434E38 File Offset: 0x00433038
	public unsafe Sprite field_Private_Sprite_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_3);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_3), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026C9 RID: 9929
	// (get) Token: 0x0600CB0F RID: 51983 RVA: 0x00434E60 File Offset: 0x00433060
	// (set) Token: 0x0600CB10 RID: 51984 RVA: 0x00434E94 File Offset: 0x00433094
	public unsafe Sprite field_Private_Sprite_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_4);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_4), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026CA RID: 9930
	// (get) Token: 0x0600CB11 RID: 51985 RVA: 0x00434EBC File Offset: 0x004330BC
	// (set) Token: 0x0600CB12 RID: 51986 RVA: 0x00434EF0 File Offset: 0x004330F0
	public unsafe Sprite field_Private_Sprite_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_5);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_5), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026CB RID: 9931
	// (get) Token: 0x0600CB13 RID: 51987 RVA: 0x00434F18 File Offset: 0x00433118
	// (set) Token: 0x0600CB14 RID: 51988 RVA: 0x00434F4C File Offset: 0x0043314C
	public unsafe Sprite field_Private_Sprite_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_6);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_6), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026CC RID: 9932
	// (get) Token: 0x0600CB15 RID: 51989 RVA: 0x00434F74 File Offset: 0x00433174
	// (set) Token: 0x0600CB16 RID: 51990 RVA: 0x00434FA8 File Offset: 0x004331A8
	public unsafe Sprite field_Private_Sprite_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_7);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_7), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026CD RID: 9933
	// (get) Token: 0x0600CB17 RID: 51991 RVA: 0x00434FD0 File Offset: 0x004331D0
	// (set) Token: 0x0600CB18 RID: 51992 RVA: 0x00435004 File Offset: 0x00433204
	public unsafe Sprite SquareTexture
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SquareTexture);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SquareTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026CE RID: 9934
	// (get) Token: 0x0600CB19 RID: 51993 RVA: 0x0043502C File Offset: 0x0043322C
	// (set) Token: 0x0600CB1A RID: 51994 RVA: 0x00435060 File Offset: 0x00433260
	public unsafe Texture2D field_Private_Texture2D_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026CF RID: 9935
	// (get) Token: 0x0600CB1B RID: 51995 RVA: 0x00435088 File Offset: 0x00433288
	// (set) Token: 0x0600CB1C RID: 51996 RVA: 0x004350BC File Offset: 0x004332BC
	public unsafe Texture2D field_Private_Texture2D_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D0 RID: 9936
	// (get) Token: 0x0600CB1D RID: 51997 RVA: 0x004350E4 File Offset: 0x004332E4
	// (set) Token: 0x0600CB1E RID: 51998 RVA: 0x00435118 File Offset: 0x00433318
	public unsafe Texture2D field_Private_Texture2D_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D1 RID: 9937
	// (get) Token: 0x0600CB1F RID: 51999 RVA: 0x00435140 File Offset: 0x00433340
	// (set) Token: 0x0600CB20 RID: 52000 RVA: 0x00435174 File Offset: 0x00433374
	public unsafe Texture2D field_Private_Texture2D_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_3);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_3), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D2 RID: 9938
	// (get) Token: 0x0600CB21 RID: 52001 RVA: 0x0043519C File Offset: 0x0043339C
	// (set) Token: 0x0600CB22 RID: 52002 RVA: 0x004351D0 File Offset: 0x004333D0
	public unsafe Texture2D field_Private_Texture2D_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_4);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_4), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D3 RID: 9939
	// (get) Token: 0x0600CB23 RID: 52003 RVA: 0x004351F8 File Offset: 0x004333F8
	// (set) Token: 0x0600CB24 RID: 52004 RVA: 0x0043522C File Offset: 0x0043342C
	public unsafe Texture2D field_Private_Texture2D_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_5);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_5), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D4 RID: 9940
	// (get) Token: 0x0600CB25 RID: 52005 RVA: 0x00435254 File Offset: 0x00433454
	// (set) Token: 0x0600CB26 RID: 52006 RVA: 0x00435288 File Offset: 0x00433488
	public unsafe Texture2D field_Private_Texture2D_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_6);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_6), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D5 RID: 9941
	// (get) Token: 0x0600CB27 RID: 52007 RVA: 0x004352B0 File Offset: 0x004334B0
	// (set) Token: 0x0600CB28 RID: 52008 RVA: 0x004352E4 File Offset: 0x004334E4
	public unsafe Texture2D field_Private_Texture2D_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_7);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_7), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D6 RID: 9942
	// (get) Token: 0x0600CB29 RID: 52009 RVA: 0x0043530C File Offset: 0x0043350C
	// (set) Token: 0x0600CB2A RID: 52010 RVA: 0x00435340 File Offset: 0x00433540
	public unsafe SnapshotCamera field_Private_SnapshotCamera_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_SnapshotCamera_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_SnapshotCamera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D7 RID: 9943
	// (get) Token: 0x0600CB2B RID: 52011 RVA: 0x00435368 File Offset: 0x00433568
	// (set) Token: 0x0600CB2C RID: 52012 RVA: 0x0043539C File Offset: 0x0043359C
	public unsafe SnapshotCamera field_Private_SnapshotCamera_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_SnapshotCamera_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SnapshotCamera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_SnapshotCamera_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D8 RID: 9944
	// (get) Token: 0x0600CB2D RID: 52013 RVA: 0x004353C4 File Offset: 0x004335C4
	// (set) Token: 0x0600CB2E RID: 52014 RVA: 0x004353F8 File Offset: 0x004335F8
	public unsafe Texture2D field_Private_Texture2D_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_8);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_8), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026D9 RID: 9945
	// (get) Token: 0x0600CB2F RID: 52015 RVA: 0x00435420 File Offset: 0x00433620
	// (set) Token: 0x0600CB30 RID: 52016 RVA: 0x00435454 File Offset: 0x00433654
	public unsafe Texture2D field_Private_Texture2D_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_9);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Texture2D_9), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026DA RID: 9946
	// (get) Token: 0x0600CB31 RID: 52017 RVA: 0x0043547C File Offset: 0x0043367C
	// (set) Token: 0x0600CB32 RID: 52018 RVA: 0x004354B0 File Offset: 0x004336B0
	public unsafe Material SnapshotMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SnapshotMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SnapshotMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026DB RID: 9947
	// (get) Token: 0x0600CB33 RID: 52019 RVA: 0x004354D8 File Offset: 0x004336D8
	// (set) Token: 0x0600CB34 RID: 52020 RVA: 0x0043550C File Offset: 0x0043370C
	public unsafe Material UnlitURPMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_UnlitURPMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_UnlitURPMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026DC RID: 9948
	// (get) Token: 0x0600CB35 RID: 52021 RVA: 0x00435534 File Offset: 0x00433734
	// (set) Token: 0x0600CB36 RID: 52022 RVA: 0x00435568 File Offset: 0x00433768
	public unsafe Material LockedTextureMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_LockedTextureMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_LockedTextureMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026DD RID: 9949
	// (get) Token: 0x0600CB37 RID: 52023 RVA: 0x00435590 File Offset: 0x00433790
	// (set) Token: 0x0600CB38 RID: 52024 RVA: 0x004355C4 File Offset: 0x004337C4
	public unsafe Material NoteSprite2023Material
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSprite2023Material);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSprite2023Material), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026DE RID: 9950
	// (get) Token: 0x0600CB39 RID: 52025 RVA: 0x004355EC File Offset: 0x004337EC
	// (set) Token: 0x0600CB3A RID: 52026 RVA: 0x00435620 File Offset: 0x00433820
	public unsafe Material NoteOutline2023Material
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteOutline2023Material);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteOutline2023Material), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026DF RID: 9951
	// (get) Token: 0x0600CB3B RID: 52027 RVA: 0x00435648 File Offset: 0x00433848
	// (set) Token: 0x0600CB3C RID: 52028 RVA: 0x0043567C File Offset: 0x0043387C
	public unsafe Material ReflectorLockedMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_ReflectorLockedMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_ReflectorLockedMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026E0 RID: 9952
	// (get) Token: 0x0600CB3D RID: 52029 RVA: 0x004356A4 File Offset: 0x004338A4
	// (set) Token: 0x0600CB3E RID: 52030 RVA: 0x004356D8 File Offset: 0x004338D8
	public unsafe Material OutlineReflectionMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_OutlineReflectionMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_OutlineReflectionMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026E1 RID: 9953
	// (get) Token: 0x0600CB3F RID: 52031 RVA: 0x00435700 File Offset: 0x00433900
	// (set) Token: 0x0600CB40 RID: 52032 RVA: 0x00435734 File Offset: 0x00433934
	public unsafe Material OutlineSnapshotMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_OutlineSnapshotMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_OutlineSnapshotMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026E2 RID: 9954
	// (get) Token: 0x0600CB41 RID: 52033 RVA: 0x0043575C File Offset: 0x0043395C
	// (set) Token: 0x0600CB42 RID: 52034 RVA: 0x00435790 File Offset: 0x00433990
	public unsafe GameObject objectToSnapshot
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_objectToSnapshot);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_objectToSnapshot), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026E3 RID: 9955
	// (get) Token: 0x0600CB43 RID: 52035 RVA: 0x004357B8 File Offset: 0x004339B8
	// (set) Token: 0x0600CB44 RID: 52036 RVA: 0x004357E0 File Offset: 0x004339E0
	public unsafe Color backgroundColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_backgroundColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_backgroundColor)) = value;
		}
	}

	// Token: 0x170026E4 RID: 9956
	// (get) Token: 0x0600CB45 RID: 52037 RVA: 0x00435804 File Offset: 0x00433A04
	// (set) Token: 0x0600CB46 RID: 52038 RVA: 0x0043582C File Offset: 0x00433A2C
	public unsafe Vector3 rotation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_rotation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_rotation)) = value;
		}
	}

	// Token: 0x170026E5 RID: 9957
	// (get) Token: 0x0600CB47 RID: 52039 RVA: 0x00435850 File Offset: 0x00433A50
	// (set) Token: 0x0600CB48 RID: 52040 RVA: 0x00435878 File Offset: 0x00433A78
	public unsafe Vector3 scale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_scale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_scale)) = value;
		}
	}

	// Token: 0x170026E6 RID: 9958
	// (get) Token: 0x0600CB49 RID: 52041 RVA: 0x0043589C File Offset: 0x00433A9C
	// (set) Token: 0x0600CB4A RID: 52042 RVA: 0x004358D0 File Offset: 0x00433AD0
	public unsafe Sprite field_Private_Sprite_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_8);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_8), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026E7 RID: 9959
	// (get) Token: 0x0600CB4B RID: 52043 RVA: 0x004358F8 File Offset: 0x00433AF8
	// (set) Token: 0x0600CB4C RID: 52044 RVA: 0x0043592C File Offset: 0x00433B2C
	public unsafe Sprite field_Private_Sprite_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_9);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_9), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026E8 RID: 9960
	// (get) Token: 0x0600CB4D RID: 52045 RVA: 0x00435954 File Offset: 0x00433B54
	// (set) Token: 0x0600CB4E RID: 52046 RVA: 0x00435988 File Offset: 0x00433B88
	public unsafe Sprite field_Private_Sprite_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_10);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_10), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026E9 RID: 9961
	// (get) Token: 0x0600CB4F RID: 52047 RVA: 0x004359B0 File Offset: 0x00433BB0
	// (set) Token: 0x0600CB50 RID: 52048 RVA: 0x004359E4 File Offset: 0x00433BE4
	public unsafe Sprite field_Private_Sprite_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_11);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_11), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026EA RID: 9962
	// (get) Token: 0x0600CB51 RID: 52049 RVA: 0x00435A0C File Offset: 0x00433C0C
	// (set) Token: 0x0600CB52 RID: 52050 RVA: 0x00435A40 File Offset: 0x00433C40
	public unsafe Sprite field_Private_Sprite_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_12);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_12), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026EB RID: 9963
	// (get) Token: 0x0600CB53 RID: 52051 RVA: 0x00435A68 File Offset: 0x00433C68
	// (set) Token: 0x0600CB54 RID: 52052 RVA: 0x00435A9C File Offset: 0x00433C9C
	public unsafe Sprite field_Private_Sprite_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_13);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_13), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026EC RID: 9964
	// (get) Token: 0x0600CB55 RID: 52053 RVA: 0x00435AC4 File Offset: 0x00433CC4
	// (set) Token: 0x0600CB56 RID: 52054 RVA: 0x00435AF8 File Offset: 0x00433CF8
	public unsafe Sprite field_Private_Sprite_14
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_14);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_14), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026ED RID: 9965
	// (get) Token: 0x0600CB57 RID: 52055 RVA: 0x00435B20 File Offset: 0x00433D20
	// (set) Token: 0x0600CB58 RID: 52056 RVA: 0x00435B54 File Offset: 0x00433D54
	public unsafe Sprite field_Private_Sprite_15
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_15);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_15), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026EE RID: 9966
	// (get) Token: 0x0600CB59 RID: 52057 RVA: 0x00435B7C File Offset: 0x00433D7C
	// (set) Token: 0x0600CB5A RID: 52058 RVA: 0x00435BB0 File Offset: 0x00433DB0
	public unsafe Sprite field_Private_Sprite_16
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_16);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_16), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026EF RID: 9967
	// (get) Token: 0x0600CB5B RID: 52059 RVA: 0x00435BD8 File Offset: 0x00433DD8
	// (set) Token: 0x0600CB5C RID: 52060 RVA: 0x00435C0C File Offset: 0x00433E0C
	public unsafe Sprite field_Private_Sprite_17
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_17);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Sprite_17), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F0 RID: 9968
	// (get) Token: 0x0600CB5D RID: 52061 RVA: 0x00435C34 File Offset: 0x00433E34
	// (set) Token: 0x0600CB5E RID: 52062 RVA: 0x00435C68 File Offset: 0x00433E68
	public unsafe Material NoteMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F1 RID: 9969
	// (get) Token: 0x0600CB5F RID: 52063 RVA: 0x00435C90 File Offset: 0x00433E90
	// (set) Token: 0x0600CB60 RID: 52064 RVA: 0x00435CC4 File Offset: 0x00433EC4
	public unsafe Material NoteMaterialSprite
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSprite);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F2 RID: 9970
	// (get) Token: 0x0600CB61 RID: 52065 RVA: 0x00435CEC File Offset: 0x00433EEC
	// (set) Token: 0x0600CB62 RID: 52066 RVA: 0x00435D20 File Offset: 0x00433F20
	public unsafe Material NoteMaterialSpriteStencil
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteStencil);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteStencil), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F3 RID: 9971
	// (get) Token: 0x0600CB63 RID: 52067 RVA: 0x00435D48 File Offset: 0x00433F48
	// (set) Token: 0x0600CB64 RID: 52068 RVA: 0x00435D7C File Offset: 0x00433F7C
	public unsafe Material NoteMaterialSpriteNormal
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteNormal);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteNormal), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F4 RID: 9972
	// (get) Token: 0x0600CB65 RID: 52069 RVA: 0x00435DA4 File Offset: 0x00433FA4
	// (set) Token: 0x0600CB66 RID: 52070 RVA: 0x00435DD8 File Offset: 0x00433FD8
	public unsafe Material NoteOutlineMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteOutlineMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteOutlineMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F5 RID: 9973
	// (get) Token: 0x0600CB67 RID: 52071 RVA: 0x00435E00 File Offset: 0x00434000
	// (set) Token: 0x0600CB68 RID: 52072 RVA: 0x00435E34 File Offset: 0x00434034
	public unsafe Material NoteGlowMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteGlowMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteGlowMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F6 RID: 9974
	// (get) Token: 0x0600CB69 RID: 52073 RVA: 0x00435E5C File Offset: 0x0043405C
	// (set) Token: 0x0600CB6A RID: 52074 RVA: 0x00435E90 File Offset: 0x00434090
	public unsafe Material NoteMaterialSpriteEditor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteEditor);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteMaterialSpriteEditor), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F7 RID: 9975
	// (get) Token: 0x0600CB6B RID: 52075 RVA: 0x00435EB8 File Offset: 0x004340B8
	// (set) Token: 0x0600CB6C RID: 52076 RVA: 0x00435EEC File Offset: 0x004340EC
	public unsafe GameObject EditorNotePrefab
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_EditorNotePrefab);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_EditorNotePrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F8 RID: 9976
	// (get) Token: 0x0600CB6D RID: 52077 RVA: 0x00435F14 File Offset: 0x00434114
	// (set) Token: 0x0600CB6E RID: 52078 RVA: 0x00435F48 File Offset: 0x00434148
	public unsafe GameObject TrackUINotePrefab
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_TrackUINotePrefab);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_TrackUINotePrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026F9 RID: 9977
	// (get) Token: 0x0600CB6F RID: 52079 RVA: 0x00435F70 File Offset: 0x00434170
	// (set) Token: 0x0600CB70 RID: 52080 RVA: 0x00435FA4 File Offset: 0x004341A4
	public unsafe Material NoteCrystalMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteCrystalMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteCrystalMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026FA RID: 9978
	// (get) Token: 0x0600CB71 RID: 52081 RVA: 0x00435FCC File Offset: 0x004341CC
	// (set) Token: 0x0600CB72 RID: 52082 RVA: 0x00436000 File Offset: 0x00434200
	public unsafe Material NoteReflectionMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteReflectionMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteReflectionMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026FB RID: 9979
	// (get) Token: 0x0600CB73 RID: 52083 RVA: 0x00436028 File Offset: 0x00434228
	// (set) Token: 0x0600CB74 RID: 52084 RVA: 0x0043605C File Offset: 0x0043425C
	public unsafe Material NoteSpecularMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSpecularMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSpecularMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026FC RID: 9980
	// (get) Token: 0x0600CB75 RID: 52085 RVA: 0x00436084 File Offset: 0x00434284
	// (set) Token: 0x0600CB76 RID: 52086 RVA: 0x004360B8 File Offset: 0x004342B8
	public unsafe Texture2D NoteBumpMap
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteBumpMap);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteBumpMap), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026FD RID: 9981
	// (get) Token: 0x0600CB77 RID: 52087 RVA: 0x004360E0 File Offset: 0x004342E0
	// (set) Token: 0x0600CB78 RID: 52088 RVA: 0x00436114 File Offset: 0x00434314
	public unsafe GameObject NoteReflectionProbe
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteReflectionProbe);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteReflectionProbe), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026FE RID: 9982
	// (get) Token: 0x0600CB79 RID: 52089 RVA: 0x0043613C File Offset: 0x0043433C
	// (set) Token: 0x0600CB7A RID: 52090 RVA: 0x00436170 File Offset: 0x00434370
	public unsafe GameObject NoteDirectionalLight1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteDirectionalLight1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteDirectionalLight1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170026FF RID: 9983
	// (get) Token: 0x0600CB7B RID: 52091 RVA: 0x00436198 File Offset: 0x00434398
	// (set) Token: 0x0600CB7C RID: 52092 RVA: 0x004361CC File Offset: 0x004343CC
	public unsafe GameObject NoteDirectionalLight2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteDirectionalLight2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteDirectionalLight2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002700 RID: 9984
	// (get) Token: 0x0600CB7D RID: 52093 RVA: 0x004361F4 File Offset: 0x004343F4
	// (set) Token: 0x0600CB7E RID: 52094 RVA: 0x00436228 File Offset: 0x00434428
	public unsafe GameObject NoteAmbientLight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteAmbientLight);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteAmbientLight), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002701 RID: 9985
	// (get) Token: 0x0600CB7F RID: 52095 RVA: 0x00436250 File Offset: 0x00434450
	// (set) Token: 0x0600CB80 RID: 52096 RVA: 0x00436284 File Offset: 0x00434484
	public unsafe Material NoteLabelOpenSansMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteLabelOpenSansMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteLabelOpenSansMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002702 RID: 9986
	// (get) Token: 0x0600CB81 RID: 52097 RVA: 0x004362AC File Offset: 0x004344AC
	// (set) Token: 0x0600CB82 RID: 52098 RVA: 0x004362E0 File Offset: 0x004344E0
	public unsafe Material LabelVerdanaMaterial
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_LabelVerdanaMaterial);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_LabelVerdanaMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002703 RID: 9987
	// (get) Token: 0x0600CB83 RID: 52099 RVA: 0x00436308 File Offset: 0x00434508
	// (set) Token: 0x0600CB84 RID: 52100 RVA: 0x0043633C File Offset: 0x0043453C
	public unsafe Mesh PlaneMesh
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_PlaneMesh);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_PlaneMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002704 RID: 9988
	// (get) Token: 0x0600CB85 RID: 52101 RVA: 0x00436364 File Offset: 0x00434564
	// (set) Token: 0x0600CB86 RID: 52102 RVA: 0x00436398 File Offset: 0x00434598
	public unsafe Mesh CubeMesh
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_CubeMesh);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_CubeMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002705 RID: 9989
	// (get) Token: 0x0600CB87 RID: 52103 RVA: 0x004363C0 File Offset: 0x004345C0
	// (set) Token: 0x0600CB88 RID: 52104 RVA: 0x004363F4 File Offset: 0x004345F4
	public unsafe Mesh SphereMesh
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SphereMesh);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SphereMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002706 RID: 9990
	// (get) Token: 0x0600CB89 RID: 52105 RVA: 0x0043641C File Offset: 0x0043461C
	// (set) Token: 0x0600CB8A RID: 52106 RVA: 0x00436450 File Offset: 0x00434650
	public unsafe GameObject Guides
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_Guides);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_Guides), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002707 RID: 9991
	// (get) Token: 0x0600CB8B RID: 52107 RVA: 0x00436478 File Offset: 0x00434678
	// (set) Token: 0x0600CB8C RID: 52108 RVA: 0x004364AC File Offset: 0x004346AC
	public unsafe MaterialPropertyBlock propertyBlock
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_propertyBlock);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_propertyBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002708 RID: 9992
	// (get) Token: 0x0600CB8D RID: 52109 RVA: 0x004364D4 File Offset: 0x004346D4
	// (set) Token: 0x0600CB8E RID: 52110 RVA: 0x004364FC File Offset: 0x004346FC
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x17002709 RID: 9993
	// (get) Token: 0x0600CB8F RID: 52111 RVA: 0x00436520 File Offset: 0x00434720
	// (set) Token: 0x0600CB90 RID: 52112 RVA: 0x00436548 File Offset: 0x00434748
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x1700270A RID: 9994
	// (get) Token: 0x0600CB91 RID: 52113 RVA: 0x0043656C File Offset: 0x0043476C
	// (set) Token: 0x0600CB92 RID: 52114 RVA: 0x00436594 File Offset: 0x00434794
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x1700270B RID: 9995
	// (get) Token: 0x0600CB93 RID: 52115 RVA: 0x004365B8 File Offset: 0x004347B8
	// (set) Token: 0x0600CB94 RID: 52116 RVA: 0x004365E0 File Offset: 0x004347E0
	public unsafe float field_Private_Single_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_2)) = value;
		}
	}

	// Token: 0x1700270C RID: 9996
	// (get) Token: 0x0600CB95 RID: 52117 RVA: 0x00436604 File Offset: 0x00434804
	// (set) Token: 0x0600CB96 RID: 52118 RVA: 0x0043662C File Offset: 0x0043482C
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x1700270D RID: 9997
	// (get) Token: 0x0600CB97 RID: 52119 RVA: 0x00436650 File Offset: 0x00434850
	// (set) Token: 0x0600CB98 RID: 52120 RVA: 0x00436678 File Offset: 0x00434878
	public unsafe int field_Private_Int32_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
		}
	}

	// Token: 0x1700270E RID: 9998
	// (get) Token: 0x0600CB99 RID: 52121 RVA: 0x0043669C File Offset: 0x0043489C
	// (set) Token: 0x0600CB9A RID: 52122 RVA: 0x004366C4 File Offset: 0x004348C4
	public unsafe float field_Private_Single_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_3)) = value;
		}
	}

	// Token: 0x1700270F RID: 9999
	// (get) Token: 0x0600CB9B RID: 52123 RVA: 0x004366E8 File Offset: 0x004348E8
	// (set) Token: 0x0600CB9C RID: 52124 RVA: 0x00436710 File Offset: 0x00434910
	public unsafe float NoteSizeFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSizeFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSizeFactor)) = value;
		}
	}

	// Token: 0x17002710 RID: 10000
	// (get) Token: 0x0600CB9D RID: 52125 RVA: 0x00436734 File Offset: 0x00434934
	// (set) Token: 0x0600CB9E RID: 52126 RVA: 0x0043675C File Offset: 0x0043495C
	public unsafe float field_Private_Single_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_4)) = value;
		}
	}

	// Token: 0x17002711 RID: 10001
	// (get) Token: 0x0600CB9F RID: 52127 RVA: 0x00436780 File Offset: 0x00434980
	// (set) Token: 0x0600CBA0 RID: 52128 RVA: 0x004367B4 File Offset: 0x004349B4
	public unsafe Material NoteSpriteEditorURP
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSpriteEditorURP);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_NoteSpriteEditorURP), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002712 RID: 10002
	// (get) Token: 0x0600CBA1 RID: 52129 RVA: 0x004367DC File Offset: 0x004349DC
	// (set) Token: 0x0600CBA2 RID: 52130 RVA: 0x00436810 File Offset: 0x00434A10
	public unsafe IRandom field_Private_IRandom_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002713 RID: 10003
	// (get) Token: 0x0600CBA3 RID: 52131 RVA: 0x00436838 File Offset: 0x00434A38
	// (set) Token: 0x0600CBA4 RID: 52132 RVA: 0x0043686C File Offset: 0x00434A6C
	public unsafe IRandom field_Private_IRandom_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002714 RID: 10004
	// (get) Token: 0x0600CBA5 RID: 52133 RVA: 0x00436894 File Offset: 0x00434A94
	// (set) Token: 0x0600CBA6 RID: 52134 RVA: 0x004368C8 File Offset: 0x00434AC8
	public unsafe IRandom field_Private_IRandom_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_IRandom_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002715 RID: 10005
	// (get) Token: 0x0600CBA7 RID: 52135 RVA: 0x004368F0 File Offset: 0x00434AF0
	// (set) Token: 0x0600CBA8 RID: 52136 RVA: 0x00436918 File Offset: 0x00434B18
	public unsafe float field_Private_Single_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_5)) = value;
		}
	}

	// Token: 0x17002716 RID: 10006
	// (get) Token: 0x0600CBA9 RID: 52137 RVA: 0x0043693C File Offset: 0x00434B3C
	// (set) Token: 0x0600CBAA RID: 52138 RVA: 0x00436964 File Offset: 0x00434B64
	public unsafe float field_Private_Single_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_6)) = value;
		}
	}

	// Token: 0x17002717 RID: 10007
	// (get) Token: 0x0600CBAB RID: 52139 RVA: 0x00436988 File Offset: 0x00434B88
	// (set) Token: 0x0600CBAC RID: 52140 RVA: 0x004369B0 File Offset: 0x00434BB0
	public unsafe float field_Private_Single_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_7)) = value;
		}
	}

	// Token: 0x17002718 RID: 10008
	// (get) Token: 0x0600CBAD RID: 52141 RVA: 0x004369D4 File Offset: 0x00434BD4
	// (set) Token: 0x0600CBAE RID: 52142 RVA: 0x004369FC File Offset: 0x00434BFC
	public unsafe float field_Private_Single_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_8)) = value;
		}
	}

	// Token: 0x17002719 RID: 10009
	// (get) Token: 0x0600CBAF RID: 52143 RVA: 0x00436A20 File Offset: 0x00434C20
	// (set) Token: 0x0600CBB0 RID: 52144 RVA: 0x00436A48 File Offset: 0x00434C48
	public unsafe float field_Private_Single_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_9)) = value;
		}
	}

	// Token: 0x1700271A RID: 10010
	// (get) Token: 0x0600CBB1 RID: 52145 RVA: 0x00436A6C File Offset: 0x00434C6C
	// (set) Token: 0x0600CBB2 RID: 52146 RVA: 0x00436A94 File Offset: 0x00434C94
	public unsafe float field_Private_Single_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_10)) = value;
		}
	}

	// Token: 0x1700271B RID: 10011
	// (get) Token: 0x0600CBB3 RID: 52147 RVA: 0x00436AB8 File Offset: 0x00434CB8
	// (set) Token: 0x0600CBB4 RID: 52148 RVA: 0x00436AEC File Offset: 0x00434CEC
	public unsafe Mesh field_Private_Mesh_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700271C RID: 10012
	// (get) Token: 0x0600CBB5 RID: 52149 RVA: 0x00436B14 File Offset: 0x00434D14
	// (set) Token: 0x0600CBB6 RID: 52150 RVA: 0x00436B48 File Offset: 0x00434D48
	public unsafe Mesh field_Private_Mesh_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700271D RID: 10013
	// (get) Token: 0x0600CBB7 RID: 52151 RVA: 0x00436B70 File Offset: 0x00434D70
	// (set) Token: 0x0600CBB8 RID: 52152 RVA: 0x00436BA4 File Offset: 0x00434DA4
	public unsafe Mesh field_Private_Mesh_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700271E RID: 10014
	// (get) Token: 0x0600CBB9 RID: 52153 RVA: 0x00436BCC File Offset: 0x00434DCC
	// (set) Token: 0x0600CBBA RID: 52154 RVA: 0x00436C00 File Offset: 0x00434E00
	public unsafe Mesh field_Private_Mesh_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_3);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_3), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700271F RID: 10015
	// (get) Token: 0x0600CBBB RID: 52155 RVA: 0x00436C28 File Offset: 0x00434E28
	// (set) Token: 0x0600CBBC RID: 52156 RVA: 0x00436C5C File Offset: 0x00434E5C
	public unsafe Mesh field_Private_Mesh_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_4);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_4), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002720 RID: 10016
	// (get) Token: 0x0600CBBD RID: 52157 RVA: 0x00436C84 File Offset: 0x00434E84
	// (set) Token: 0x0600CBBE RID: 52158 RVA: 0x00436CB8 File Offset: 0x00434EB8
	public unsafe Mesh field_Private_Mesh_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_5);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_5), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002721 RID: 10017
	// (get) Token: 0x0600CBBF RID: 52159 RVA: 0x00436CE0 File Offset: 0x00434EE0
	// (set) Token: 0x0600CBC0 RID: 52160 RVA: 0x00436D14 File Offset: 0x00434F14
	public unsafe Mesh field_Private_Mesh_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_6);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Mesh_6), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002722 RID: 10018
	// (get) Token: 0x0600CBC1 RID: 52161 RVA: 0x00436D3C File Offset: 0x00434F3C
	// (set) Token: 0x0600CBC2 RID: 52162 RVA: 0x00436D64 File Offset: 0x00434F64
	public unsafe float field_Private_Single_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_11)) = value;
		}
	}

	// Token: 0x17002723 RID: 10019
	// (get) Token: 0x0600CBC3 RID: 52163 RVA: 0x00436D88 File Offset: 0x00434F88
	// (set) Token: 0x0600CBC4 RID: 52164 RVA: 0x00436DB0 File Offset: 0x00434FB0
	public unsafe float field_Private_Single_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_12)) = value;
		}
	}

	// Token: 0x17002724 RID: 10020
	// (get) Token: 0x0600CBC5 RID: 52165 RVA: 0x00436DD4 File Offset: 0x00434FD4
	// (set) Token: 0x0600CBC6 RID: 52166 RVA: 0x00436DFC File Offset: 0x00434FFC
	public unsafe float field_Private_Single_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_13);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_13)) = value;
		}
	}

	// Token: 0x17002725 RID: 10021
	// (get) Token: 0x0600CBC7 RID: 52167 RVA: 0x00436E20 File Offset: 0x00435020
	// (set) Token: 0x0600CBC8 RID: 52168 RVA: 0x00436E48 File Offset: 0x00435048
	public unsafe float field_Private_Single_14
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_14);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_14)) = value;
		}
	}

	// Token: 0x17002726 RID: 10022
	// (get) Token: 0x0600CBC9 RID: 52169 RVA: 0x00436E6C File Offset: 0x0043506C
	// (set) Token: 0x0600CBCA RID: 52170 RVA: 0x00436E94 File Offset: 0x00435094
	public unsafe float field_Private_Single_15
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_15);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_15)) = value;
		}
	}

	// Token: 0x17002727 RID: 10023
	// (get) Token: 0x0600CBCB RID: 52171 RVA: 0x00436EB8 File Offset: 0x004350B8
	// (set) Token: 0x0600CBCC RID: 52172 RVA: 0x00436EE0 File Offset: 0x004350E0
	public unsafe int field_Private_Int32_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
		}
	}

	// Token: 0x17002728 RID: 10024
	// (get) Token: 0x0600CBCD RID: 52173 RVA: 0x00436F04 File Offset: 0x00435104
	// (set) Token: 0x0600CBCE RID: 52174 RVA: 0x00436F2C File Offset: 0x0043512C
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x17002729 RID: 10025
	// (get) Token: 0x0600CBCF RID: 52175 RVA: 0x00436F50 File Offset: 0x00435150
	// (set) Token: 0x0600CBD0 RID: 52176 RVA: 0x00436F78 File Offset: 0x00435178
	public unsafe float field_Private_Single_16
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_16);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_16)) = value;
		}
	}

	// Token: 0x1700272A RID: 10026
	// (get) Token: 0x0600CBD1 RID: 52177 RVA: 0x00436F9C File Offset: 0x0043519C
	// (set) Token: 0x0600CBD2 RID: 52178 RVA: 0x00436FD0 File Offset: 0x004351D0
	public unsafe Light SnapshotLight1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SnapshotLight1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SnapshotLight1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700272B RID: 10027
	// (get) Token: 0x0600CBD3 RID: 52179 RVA: 0x00436FF8 File Offset: 0x004351F8
	// (set) Token: 0x0600CBD4 RID: 52180 RVA: 0x0043702C File Offset: 0x0043522C
	public unsafe Light SnapshotLight2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SnapshotLight2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_SnapshotLight2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700272C RID: 10028
	// (get) Token: 0x0600CBD5 RID: 52181 RVA: 0x00437054 File Offset: 0x00435254
	// (set) Token: 0x0600CBD6 RID: 52182 RVA: 0x00437088 File Offset: 0x00435288
	public unsafe GameObject field_Private_GameObject_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_GameObject_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_GameObject_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700272D RID: 10029
	// (get) Token: 0x0600CBD7 RID: 52183 RVA: 0x004370B0 File Offset: 0x004352B0
	// (set) Token: 0x0600CBD8 RID: 52184 RVA: 0x004370D9 File Offset: 0x004352D9
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700272E RID: 10030
	// (get) Token: 0x0600CBD9 RID: 52185 RVA: 0x00437100 File Offset: 0x00435300
	// (set) Token: 0x0600CBDA RID: 52186 RVA: 0x00437128 File Offset: 0x00435328
	public unsafe float field_Private_Single_17
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_17);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_17)) = value;
		}
	}

	// Token: 0x1700272F RID: 10031
	// (get) Token: 0x0600CBDB RID: 52187 RVA: 0x0043714C File Offset: 0x0043534C
	// (set) Token: 0x0600CBDC RID: 52188 RVA: 0x00437180 File Offset: 0x00435380
	public unsafe Il2CppStructArray<Vector3> field_Private_Il2CppStructArray_1_Vector3_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002730 RID: 10032
	// (get) Token: 0x0600CBDD RID: 52189 RVA: 0x004371A8 File Offset: 0x004353A8
	// (set) Token: 0x0600CBDE RID: 52190 RVA: 0x004371DC File Offset: 0x004353DC
	public unsafe Il2CppStructArray<int> field_Private_Il2CppStructArray_1_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002731 RID: 10033
	// (get) Token: 0x0600CBDF RID: 52191 RVA: 0x00437204 File Offset: 0x00435404
	// (set) Token: 0x0600CBE0 RID: 52192 RVA: 0x00437238 File Offset: 0x00435438
	public unsafe Il2CppStructArray<Vector4> field_Private_Il2CppStructArray_1_Vector4_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector4_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector4_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002732 RID: 10034
	// (get) Token: 0x0600CBE1 RID: 52193 RVA: 0x00437260 File Offset: 0x00435460
	// (set) Token: 0x0600CBE2 RID: 52194 RVA: 0x00437294 File Offset: 0x00435494
	public unsafe Il2CppStructArray<Vector2> field_Private_Il2CppStructArray_1_Vector2_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002733 RID: 10035
	// (get) Token: 0x0600CBE3 RID: 52195 RVA: 0x004372BC File Offset: 0x004354BC
	// (set) Token: 0x0600CBE4 RID: 52196 RVA: 0x004372F0 File Offset: 0x004354F0
	public unsafe Il2CppStructArray<Vector2> field_Private_Il2CppStructArray_1_Vector2_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002734 RID: 10036
	// (get) Token: 0x0600CBE5 RID: 52197 RVA: 0x00437318 File Offset: 0x00435518
	// (set) Token: 0x0600CBE6 RID: 52198 RVA: 0x0043734C File Offset: 0x0043554C
	public unsafe Il2CppReferenceArray<Mesh> field_Private_Il2CppReferenceArray_1_Mesh_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Mesh>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002735 RID: 10037
	// (get) Token: 0x0600CBE7 RID: 52199 RVA: 0x00437374 File Offset: 0x00435574
	// (set) Token: 0x0600CBE8 RID: 52200 RVA: 0x004373A8 File Offset: 0x004355A8
	public unsafe Il2CppReferenceArray<Mesh> field_Private_Il2CppReferenceArray_1_Mesh_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Mesh>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002736 RID: 10038
	// (get) Token: 0x0600CBE9 RID: 52201 RVA: 0x004373D0 File Offset: 0x004355D0
	// (set) Token: 0x0600CBEA RID: 52202 RVA: 0x004373F8 File Offset: 0x004355F8
	public unsafe float field_Private_Single_18
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_18);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_18)) = value;
		}
	}

	// Token: 0x17002737 RID: 10039
	// (get) Token: 0x0600CBEB RID: 52203 RVA: 0x0043741C File Offset: 0x0043561C
	// (set) Token: 0x0600CBEC RID: 52204 RVA: 0x00437445 File Offset: 0x00435645
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17002738 RID: 10040
	// (get) Token: 0x0600CBED RID: 52205 RVA: 0x0043746C File Offset: 0x0043566C
	// (set) Token: 0x0600CBEE RID: 52206 RVA: 0x00437494 File Offset: 0x00435694
	public unsafe float RoundEdges
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundEdges);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundEdges)) = value;
		}
	}

	// Token: 0x17002739 RID: 10041
	// (get) Token: 0x0600CBEF RID: 52207 RVA: 0x004374B8 File Offset: 0x004356B8
	// (set) Token: 0x0600CBF0 RID: 52208 RVA: 0x004374E0 File Offset: 0x004356E0
	public unsafe float RoundTopLeft
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundTopLeft);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundTopLeft)) = value;
		}
	}

	// Token: 0x1700273A RID: 10042
	// (get) Token: 0x0600CBF1 RID: 52209 RVA: 0x00437504 File Offset: 0x00435704
	// (set) Token: 0x0600CBF2 RID: 52210 RVA: 0x0043752C File Offset: 0x0043572C
	public unsafe float RoundTopRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundTopRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundTopRight)) = value;
		}
	}

	// Token: 0x1700273B RID: 10043
	// (get) Token: 0x0600CBF3 RID: 52211 RVA: 0x00437550 File Offset: 0x00435750
	// (set) Token: 0x0600CBF4 RID: 52212 RVA: 0x00437578 File Offset: 0x00435778
	public unsafe float RoundBottomLeft
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundBottomLeft);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundBottomLeft)) = value;
		}
	}

	// Token: 0x1700273C RID: 10044
	// (get) Token: 0x0600CBF5 RID: 52213 RVA: 0x0043759C File Offset: 0x0043579C
	// (set) Token: 0x0600CBF6 RID: 52214 RVA: 0x004375C4 File Offset: 0x004357C4
	public unsafe float RoundBottomRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundBottomRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_RoundBottomRight)) = value;
		}
	}

	// Token: 0x1700273D RID: 10045
	// (get) Token: 0x0600CBF7 RID: 52215 RVA: 0x004375E8 File Offset: 0x004357E8
	// (set) Token: 0x0600CBF8 RID: 52216 RVA: 0x00437610 File Offset: 0x00435810
	public unsafe bool UsePercentage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_UsePercentage);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_UsePercentage)) = value;
		}
	}

	// Token: 0x1700273E RID: 10046
	// (get) Token: 0x0600CBF9 RID: 52217 RVA: 0x00437634 File Offset: 0x00435834
	// (set) Token: 0x0600CBFA RID: 52218 RVA: 0x0043765C File Offset: 0x0043585C
	public unsafe float Scale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_Scale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_Scale)) = value;
		}
	}

	// Token: 0x1700273F RID: 10047
	// (get) Token: 0x0600CBFB RID: 52219 RVA: 0x00437680 File Offset: 0x00435880
	// (set) Token: 0x0600CBFC RID: 52220 RVA: 0x004376A8 File Offset: 0x004358A8
	public unsafe int CornerVertexCount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_CornerVertexCount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_CornerVertexCount)) = value;
		}
	}

	// Token: 0x17002740 RID: 10048
	// (get) Token: 0x0600CBFD RID: 52221 RVA: 0x004376CC File Offset: 0x004358CC
	// (set) Token: 0x0600CBFE RID: 52222 RVA: 0x004376F4 File Offset: 0x004358F4
	public unsafe bool CreateUV
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_CreateUV);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_CreateUV)) = value;
		}
	}

	// Token: 0x17002741 RID: 10049
	// (get) Token: 0x0600CBFF RID: 52223 RVA: 0x00437718 File Offset: 0x00435918
	// (set) Token: 0x0600CC00 RID: 52224 RVA: 0x00437740 File Offset: 0x00435940
	public unsafe bool FlipBackFaceUV
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_FlipBackFaceUV);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_FlipBackFaceUV)) = value;
		}
	}

	// Token: 0x17002742 RID: 10050
	// (get) Token: 0x0600CC01 RID: 52225 RVA: 0x00437764 File Offset: 0x00435964
	// (set) Token: 0x0600CC02 RID: 52226 RVA: 0x0043778C File Offset: 0x0043598C
	public unsafe bool DoubleSided
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_DoubleSided);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_DoubleSided)) = value;
		}
	}

	// Token: 0x17002743 RID: 10051
	// (get) Token: 0x0600CC03 RID: 52227 RVA: 0x004377B0 File Offset: 0x004359B0
	// (set) Token: 0x0600CC04 RID: 52228 RVA: 0x004377E4 File Offset: 0x004359E4
	public unsafe Il2CppStructArray<Vector3> field_Private_Il2CppStructArray_1_Vector3_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002744 RID: 10052
	// (get) Token: 0x0600CC05 RID: 52229 RVA: 0x0043780C File Offset: 0x00435A0C
	// (set) Token: 0x0600CC06 RID: 52230 RVA: 0x00437840 File Offset: 0x00435A40
	public unsafe Il2CppStructArray<Vector3> field_Private_Il2CppStructArray_1_Vector3_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002745 RID: 10053
	// (get) Token: 0x0600CC07 RID: 52231 RVA: 0x00437868 File Offset: 0x00435A68
	// (set) Token: 0x0600CC08 RID: 52232 RVA: 0x0043789C File Offset: 0x00435A9C
	public unsafe Il2CppStructArray<Vector2> field_Private_Il2CppStructArray_1_Vector2_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002746 RID: 10054
	// (get) Token: 0x0600CC09 RID: 52233 RVA: 0x004378C4 File Offset: 0x00435AC4
	// (set) Token: 0x0600CC0A RID: 52234 RVA: 0x004378F8 File Offset: 0x00435AF8
	public unsafe Il2CppStructArray<int> field_Private_Il2CppStructArray_1_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17002747 RID: 10055
	// (get) Token: 0x0600CC0B RID: 52235 RVA: 0x00437920 File Offset: 0x00435B20
	// (set) Token: 0x0600CC0C RID: 52236 RVA: 0x00437948 File Offset: 0x00435B48
	public unsafe float field_Private_Single_19
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_19);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.NativeFieldInfoPtr_field_Private_Single_19)) = value;
		}
	}

	// Token: 0x0400A434 RID: 42036
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_NoteAnimation_0;

	// Token: 0x0400A435 RID: 42037
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_NoteAnimation_1;

	// Token: 0x0400A436 RID: 42038
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x0400A437 RID: 42039
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x0400A438 RID: 42040
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x0400A439 RID: 42041
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x0400A43A RID: 42042
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAnimation;

	// Token: 0x0400A43B RID: 42043
	private static readonly IntPtr NativeFieldInfoPtr_NoteOperations;

	// Token: 0x0400A43C RID: 42044
	private static readonly IntPtr NativeFieldInfoPtr_engine;

	// Token: 0x0400A43D RID: 42045
	private static readonly IntPtr NativeFieldInfoPtr_notes;

	// Token: 0x0400A43E RID: 42046
	private static readonly IntPtr NativeFieldInfoPtr_noteTraces;

	// Token: 0x0400A43F RID: 42047
	private static readonly IntPtr NativeFieldInfoPtr_noteLabels;

	// Token: 0x0400A440 RID: 42048
	private static readonly IntPtr NativeFieldInfoPtr_noteCornerRadius;

	// Token: 0x0400A441 RID: 42049
	private static readonly IntPtr NativeFieldInfoPtr_whiteKeyWidthFactor;

	// Token: 0x0400A442 RID: 42050
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_0;

	// Token: 0x0400A443 RID: 42051
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_0;

	// Token: 0x0400A444 RID: 42052
	private static readonly IntPtr NativeFieldInfoPtr_decayTime;

	// Token: 0x0400A445 RID: 42053
	private static readonly IntPtr NativeFieldInfoPtr_noteTraceDecayTime;

	// Token: 0x0400A446 RID: 42054
	private static readonly IntPtr NativeFieldInfoPtr_fadeInLength;

	// Token: 0x0400A447 RID: 42055
	private static readonly IntPtr NativeFieldInfoPtr_fadeLength;

	// Token: 0x0400A448 RID: 42056
	private static readonly IntPtr NativeFieldInfoPtr_fadeLengthOriginal;

	// Token: 0x0400A449 RID: 42057
	private static readonly IntPtr NativeFieldInfoPtr_traceFadeInLength;

	// Token: 0x0400A44A RID: 42058
	private static readonly IntPtr NativeFieldInfoPtr_traceFadeLength;

	// Token: 0x0400A44B RID: 42059
	private static readonly IntPtr NativeFieldInfoPtr_traceFadeLengthOriginal;

	// Token: 0x0400A44C RID: 42060
	private static readonly IntPtr NativeFieldInfoPtr_gradientHueRangeLength;

	// Token: 0x0400A44D RID: 42061
	private static readonly IntPtr NativeFieldInfoPtr_horizontalOffsetFactor;

	// Token: 0x0400A44E RID: 42062
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_0;

	// Token: 0x0400A44F RID: 42063
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_1;

	// Token: 0x0400A450 RID: 42064
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_2;

	// Token: 0x0400A451 RID: 42065
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_3;

	// Token: 0x0400A452 RID: 42066
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_4;

	// Token: 0x0400A453 RID: 42067
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_5;

	// Token: 0x0400A454 RID: 42068
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_6;

	// Token: 0x0400A455 RID: 42069
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_7;

	// Token: 0x0400A456 RID: 42070
	private static readonly IntPtr NativeFieldInfoPtr_SquareTexture;

	// Token: 0x0400A457 RID: 42071
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_0;

	// Token: 0x0400A458 RID: 42072
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_1;

	// Token: 0x0400A459 RID: 42073
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_2;

	// Token: 0x0400A45A RID: 42074
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_3;

	// Token: 0x0400A45B RID: 42075
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_4;

	// Token: 0x0400A45C RID: 42076
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_5;

	// Token: 0x0400A45D RID: 42077
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_6;

	// Token: 0x0400A45E RID: 42078
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_7;

	// Token: 0x0400A45F RID: 42079
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_SnapshotCamera_0;

	// Token: 0x0400A460 RID: 42080
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_SnapshotCamera_1;

	// Token: 0x0400A461 RID: 42081
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_8;

	// Token: 0x0400A462 RID: 42082
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture2D_9;

	// Token: 0x0400A463 RID: 42083
	private static readonly IntPtr NativeFieldInfoPtr_SnapshotMaterial;

	// Token: 0x0400A464 RID: 42084
	private static readonly IntPtr NativeFieldInfoPtr_UnlitURPMaterial;

	// Token: 0x0400A465 RID: 42085
	private static readonly IntPtr NativeFieldInfoPtr_LockedTextureMaterial;

	// Token: 0x0400A466 RID: 42086
	private static readonly IntPtr NativeFieldInfoPtr_NoteSprite2023Material;

	// Token: 0x0400A467 RID: 42087
	private static readonly IntPtr NativeFieldInfoPtr_NoteOutline2023Material;

	// Token: 0x0400A468 RID: 42088
	private static readonly IntPtr NativeFieldInfoPtr_ReflectorLockedMaterial;

	// Token: 0x0400A469 RID: 42089
	private static readonly IntPtr NativeFieldInfoPtr_OutlineReflectionMaterial;

	// Token: 0x0400A46A RID: 42090
	private static readonly IntPtr NativeFieldInfoPtr_OutlineSnapshotMaterial;

	// Token: 0x0400A46B RID: 42091
	private static readonly IntPtr NativeFieldInfoPtr_objectToSnapshot;

	// Token: 0x0400A46C RID: 42092
	private static readonly IntPtr NativeFieldInfoPtr_backgroundColor;

	// Token: 0x0400A46D RID: 42093
	private static readonly IntPtr NativeFieldInfoPtr_rotation;

	// Token: 0x0400A46E RID: 42094
	private static readonly IntPtr NativeFieldInfoPtr_scale;

	// Token: 0x0400A46F RID: 42095
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_8;

	// Token: 0x0400A470 RID: 42096
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_9;

	// Token: 0x0400A471 RID: 42097
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_10;

	// Token: 0x0400A472 RID: 42098
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_11;

	// Token: 0x0400A473 RID: 42099
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_12;

	// Token: 0x0400A474 RID: 42100
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_13;

	// Token: 0x0400A475 RID: 42101
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_14;

	// Token: 0x0400A476 RID: 42102
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_15;

	// Token: 0x0400A477 RID: 42103
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_16;

	// Token: 0x0400A478 RID: 42104
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Sprite_17;

	// Token: 0x0400A479 RID: 42105
	private static readonly IntPtr NativeFieldInfoPtr_NoteMaterial;

	// Token: 0x0400A47A RID: 42106
	private static readonly IntPtr NativeFieldInfoPtr_NoteMaterialSprite;

	// Token: 0x0400A47B RID: 42107
	private static readonly IntPtr NativeFieldInfoPtr_NoteMaterialSpriteStencil;

	// Token: 0x0400A47C RID: 42108
	private static readonly IntPtr NativeFieldInfoPtr_NoteMaterialSpriteNormal;

	// Token: 0x0400A47D RID: 42109
	private static readonly IntPtr NativeFieldInfoPtr_NoteOutlineMaterial;

	// Token: 0x0400A47E RID: 42110
	private static readonly IntPtr NativeFieldInfoPtr_NoteGlowMaterial;

	// Token: 0x0400A47F RID: 42111
	private static readonly IntPtr NativeFieldInfoPtr_NoteMaterialSpriteEditor;

	// Token: 0x0400A480 RID: 42112
	private static readonly IntPtr NativeFieldInfoPtr_EditorNotePrefab;

	// Token: 0x0400A481 RID: 42113
	private static readonly IntPtr NativeFieldInfoPtr_TrackUINotePrefab;

	// Token: 0x0400A482 RID: 42114
	private static readonly IntPtr NativeFieldInfoPtr_NoteCrystalMaterial;

	// Token: 0x0400A483 RID: 42115
	private static readonly IntPtr NativeFieldInfoPtr_NoteReflectionMaterial;

	// Token: 0x0400A484 RID: 42116
	private static readonly IntPtr NativeFieldInfoPtr_NoteSpecularMaterial;

	// Token: 0x0400A485 RID: 42117
	private static readonly IntPtr NativeFieldInfoPtr_NoteBumpMap;

	// Token: 0x0400A486 RID: 42118
	private static readonly IntPtr NativeFieldInfoPtr_NoteReflectionProbe;

	// Token: 0x0400A487 RID: 42119
	private static readonly IntPtr NativeFieldInfoPtr_NoteDirectionalLight1;

	// Token: 0x0400A488 RID: 42120
	private static readonly IntPtr NativeFieldInfoPtr_NoteDirectionalLight2;

	// Token: 0x0400A489 RID: 42121
	private static readonly IntPtr NativeFieldInfoPtr_NoteAmbientLight;

	// Token: 0x0400A48A RID: 42122
	private static readonly IntPtr NativeFieldInfoPtr_NoteLabelOpenSansMaterial;

	// Token: 0x0400A48B RID: 42123
	private static readonly IntPtr NativeFieldInfoPtr_LabelVerdanaMaterial;

	// Token: 0x0400A48C RID: 42124
	private static readonly IntPtr NativeFieldInfoPtr_PlaneMesh;

	// Token: 0x0400A48D RID: 42125
	private static readonly IntPtr NativeFieldInfoPtr_CubeMesh;

	// Token: 0x0400A48E RID: 42126
	private static readonly IntPtr NativeFieldInfoPtr_SphereMesh;

	// Token: 0x0400A48F RID: 42127
	private static readonly IntPtr NativeFieldInfoPtr_Guides;

	// Token: 0x0400A490 RID: 42128
	private static readonly IntPtr NativeFieldInfoPtr_propertyBlock;

	// Token: 0x0400A491 RID: 42129
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x0400A492 RID: 42130
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x0400A493 RID: 42131
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x0400A494 RID: 42132
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

	// Token: 0x0400A495 RID: 42133
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x0400A496 RID: 42134
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

	// Token: 0x0400A497 RID: 42135
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

	// Token: 0x0400A498 RID: 42136
	private static readonly IntPtr NativeFieldInfoPtr_NoteSizeFactor;

	// Token: 0x0400A499 RID: 42137
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

	// Token: 0x0400A49A RID: 42138
	private static readonly IntPtr NativeFieldInfoPtr_NoteSpriteEditorURP;

	// Token: 0x0400A49B RID: 42139
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_IRandom_0;

	// Token: 0x0400A49C RID: 42140
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_IRandom_1;

	// Token: 0x0400A49D RID: 42141
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_IRandom_2;

	// Token: 0x0400A49E RID: 42142
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

	// Token: 0x0400A49F RID: 42143
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_6;

	// Token: 0x0400A4A0 RID: 42144
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_7;

	// Token: 0x0400A4A1 RID: 42145
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_8;

	// Token: 0x0400A4A2 RID: 42146
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_9;

	// Token: 0x0400A4A3 RID: 42147
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_10;

	// Token: 0x0400A4A4 RID: 42148
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_0;

	// Token: 0x0400A4A5 RID: 42149
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_1;

	// Token: 0x0400A4A6 RID: 42150
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_2;

	// Token: 0x0400A4A7 RID: 42151
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_3;

	// Token: 0x0400A4A8 RID: 42152
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_4;

	// Token: 0x0400A4A9 RID: 42153
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_5;

	// Token: 0x0400A4AA RID: 42154
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_6;

	// Token: 0x0400A4AB RID: 42155
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_11;

	// Token: 0x0400A4AC RID: 42156
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_12;

	// Token: 0x0400A4AD RID: 42157
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_13;

	// Token: 0x0400A4AE RID: 42158
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_14;

	// Token: 0x0400A4AF RID: 42159
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_15;

	// Token: 0x0400A4B0 RID: 42160
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

	// Token: 0x0400A4B1 RID: 42161
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x0400A4B2 RID: 42162
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_16;

	// Token: 0x0400A4B3 RID: 42163
	private static readonly IntPtr NativeFieldInfoPtr_SnapshotLight1;

	// Token: 0x0400A4B4 RID: 42164
	private static readonly IntPtr NativeFieldInfoPtr_SnapshotLight2;

	// Token: 0x0400A4B5 RID: 42165
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_1;

	// Token: 0x0400A4B6 RID: 42166
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x0400A4B7 RID: 42167
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_17;

	// Token: 0x0400A4B8 RID: 42168
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_0;

	// Token: 0x0400A4B9 RID: 42169
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0;

	// Token: 0x0400A4BA RID: 42170
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector4_0;

	// Token: 0x0400A4BB RID: 42171
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_0;

	// Token: 0x0400A4BC RID: 42172
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_1;

	// Token: 0x0400A4BD RID: 42173
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_1;

	// Token: 0x0400A4BE RID: 42174
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Mesh_2;

	// Token: 0x0400A4BF RID: 42175
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_18;

	// Token: 0x0400A4C0 RID: 42176
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x0400A4C1 RID: 42177
	private static readonly IntPtr NativeFieldInfoPtr_RoundEdges;

	// Token: 0x0400A4C2 RID: 42178
	private static readonly IntPtr NativeFieldInfoPtr_RoundTopLeft;

	// Token: 0x0400A4C3 RID: 42179
	private static readonly IntPtr NativeFieldInfoPtr_RoundTopRight;

	// Token: 0x0400A4C4 RID: 42180
	private static readonly IntPtr NativeFieldInfoPtr_RoundBottomLeft;

	// Token: 0x0400A4C5 RID: 42181
	private static readonly IntPtr NativeFieldInfoPtr_RoundBottomRight;

	// Token: 0x0400A4C6 RID: 42182
	private static readonly IntPtr NativeFieldInfoPtr_UsePercentage;

	// Token: 0x0400A4C7 RID: 42183
	private static readonly IntPtr NativeFieldInfoPtr_Scale;

	// Token: 0x0400A4C8 RID: 42184
	private static readonly IntPtr NativeFieldInfoPtr_CornerVertexCount;

	// Token: 0x0400A4C9 RID: 42185
	private static readonly IntPtr NativeFieldInfoPtr_CreateUV;

	// Token: 0x0400A4CA RID: 42186
	private static readonly IntPtr NativeFieldInfoPtr_FlipBackFaceUV;

	// Token: 0x0400A4CB RID: 42187
	private static readonly IntPtr NativeFieldInfoPtr_DoubleSided;

	// Token: 0x0400A4CC RID: 42188
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_1;

	// Token: 0x0400A4CD RID: 42189
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector3_2;

	// Token: 0x0400A4CE RID: 42190
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Vector2_2;

	// Token: 0x0400A4CF RID: 42191
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_1;

	// Token: 0x0400A4D0 RID: 42192
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_19;

	// Token: 0x0400A4D1 RID: 42193
	private static readonly IntPtr NativeMethodInfoPtr_RemoveAllChildren_Public_Void_GameObject_0;

	// Token: 0x0400A4D2 RID: 42194
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_PDM_0;

	// Token: 0x0400A4D3 RID: 42195
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_PDM_0;

	// Token: 0x0400A4D4 RID: 42196
	private static readonly IntPtr NativeMethodInfoPtr_CreateNoteSprites_Public_IEnumerator_0;

	// Token: 0x0400A4D5 RID: 42197
	private static readonly IntPtr NativeMethodInfoPtr_GetUVRand_Public_Single_0;

	// Token: 0x0400A4D6 RID: 42198
	private static readonly IntPtr NativeMethodInfoPtr_GetSmallDrawWidth_Public_Single_0;

	// Token: 0x0400A4D7 RID: 42199
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Note_Sprite_Texture2D_PDM_0;

	// Token: 0x0400A4D8 RID: 42200
	private static readonly IntPtr NativeMethodInfoPtr_GetNoteTraceOpacity_Public_Single_Note_Single_0;

	// Token: 0x0400A4D9 RID: 42201
	private static readonly IntPtr NativeMethodInfoPtr_UpdateNoteSpriteRenderers_Public_Void_GameObject_Note_Boolean_0;

	// Token: 0x0400A4DA RID: 42202
	private static readonly IntPtr NativeMethodInfoPtr_GetLabelColor_Public_Color_Int32_Single_0;

	// Token: 0x0400A4DB RID: 42203
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0400A4DC RID: 42204
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_0;

	// Token: 0x0400A4DD RID: 42205
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x0400A4DE RID: 42206
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteGlowSprite_Public_Void_Note_Sprite_Texture2D_0;

	// Token: 0x0400A4DF RID: 42207
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_0;

	// Token: 0x0400A4E0 RID: 42208
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

	// Token: 0x0400A4E1 RID: 42209
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_PDM_1;

	// Token: 0x0400A4E2 RID: 42210
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_0;

	// Token: 0x0400A4E3 RID: 42211
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteDrawWidthHeight_Public_Void_Note_0;

	// Token: 0x0400A4E4 RID: 42212
	private static readonly IntPtr NativeMethodInfoPtr_SetNotePositionVariables_Public_Void_Note_0;

	// Token: 0x0400A4E5 RID: 42213
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x0400A4E6 RID: 42214
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x0400A4E7 RID: 42215
	private static readonly IntPtr NativeMethodInfoPtr_SetNotesUVOffset_Public_Void_0;

	// Token: 0x0400A4E8 RID: 42216
	private static readonly IntPtr NativeMethodInfoPtr_UpdateMeshVertices_Public_Void_Mesh_Single_Single_Il2CppStructArray_1_Vector3_Boolean_Boolean_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Vector3_Il2CppStructArray_1_Vector4_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Vector2_0;

	// Token: 0x0400A4E9 RID: 42217
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Note_PDM_0;

	// Token: 0x0400A4EA RID: 42218
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_PDM_0;

	// Token: 0x0400A4EB RID: 42219
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_0;

	// Token: 0x0400A4EC RID: 42220
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x0400A4ED RID: 42221
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

	// Token: 0x0400A4EE RID: 42222
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Note_Sprite_Texture2D_PDM_1;

	// Token: 0x0400A4EF RID: 42223
	private static readonly IntPtr NativeMethodInfoPtr_AddGlowToNote_Public_Void_GameObject_GameObject_Note_0;

	// Token: 0x0400A4F0 RID: 42224
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_2;

	// Token: 0x0400A4F1 RID: 42225
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x0400A4F2 RID: 42226
	private static readonly IntPtr NativeMethodInfoPtr_CreateNoteSnapshotMesh_Public_Void_0;

	// Token: 0x0400A4F3 RID: 42227
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Color_0;

	// Token: 0x0400A4F4 RID: 42228
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

	// Token: 0x0400A4F5 RID: 42229
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x0400A4F6 RID: 42230
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_1;

	// Token: 0x0400A4F7 RID: 42231
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_0;

	// Token: 0x0400A4F8 RID: 42232
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_0;

	// Token: 0x0400A4F9 RID: 42233
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_0;

	// Token: 0x0400A4FA RID: 42234
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_PDM_1;

	// Token: 0x0400A4FB RID: 42235
	private static readonly IntPtr NativeMethodInfoPtr_GetPitchColor_Public_Color_Int32_Single_Boolean_0;

	// Token: 0x0400A4FC RID: 42236
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_0;

	// Token: 0x0400A4FD RID: 42237
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Note_Single_PDM_0;

	// Token: 0x0400A4FE RID: 42238
	private static readonly IntPtr NativeMethodInfoPtr_SetBlackKeyDarkness_Public_Void_0;

	// Token: 0x0400A4FF RID: 42239
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteColor_Public_Void_Note_Single_Single_Single_0;

	// Token: 0x0400A500 RID: 42240
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_2;

	// Token: 0x0400A501 RID: 42241
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Color_GameObject_PDM_0;

	// Token: 0x0400A502 RID: 42242
	private static readonly IntPtr NativeMethodInfoPtr_FeatherTexturePixelsOut_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Boolean_0;

	// Token: 0x0400A503 RID: 42243
	private static readonly IntPtr NativeMethodInfoPtr_CheckNoteWidthAgainstMinimum_Public_Void_0;

	// Token: 0x0400A504 RID: 42244
	private static readonly IntPtr NativeMethodInfoPtr_SetWhiteKeyWidthFactor_Public_Void_0;

	// Token: 0x0400A505 RID: 42245
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0;

	// Token: 0x0400A506 RID: 42246
	private static readonly IntPtr NativeMethodInfoPtr_UpdateNote_Public_Void_Note_Single_Single_Int32_Boolean_Boolean_0;

	// Token: 0x0400A507 RID: 42247
	private static readonly IntPtr NativeMethodInfoPtr_SetAllNotesColor_Public_Void_0;

	// Token: 0x0400A508 RID: 42248
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_1;

	// Token: 0x0400A509 RID: 42249
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_0;

	// Token: 0x0400A50A RID: 42250
	private static readonly IntPtr NativeMethodInfoPtr_GetSelectionColor_Public_Color_Color_1;

	// Token: 0x0400A50B RID: 42251
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_0;

	// Token: 0x0400A50C RID: 42252
	private static readonly IntPtr NativeMethodInfoPtr_SetCircleNoteColor_Public_Void_Note_0;

	// Token: 0x0400A50D RID: 42253
	private static readonly IntPtr NativeMethodInfoPtr_GetNoteColor_Public_Color_Note_0;

	// Token: 0x0400A50E RID: 42254
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

	// Token: 0x0400A50F RID: 42255
	private static readonly IntPtr NativeMethodInfoPtr_OutlineIsOn_Public_Boolean_2;

	// Token: 0x0400A510 RID: 42256
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_GameObject_Note_0;

	// Token: 0x0400A511 RID: 42257
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x0400A512 RID: 42258
	private static readonly IntPtr NativeMethodInfoPtr_GetNotePositionValue_Public_Single_Single_Boolean_Boolean_0;

	// Token: 0x0400A513 RID: 42259
	private static readonly IntPtr NativeMethodInfoPtr_GetWhiteKeyPitch_Public_Single_Int32_0;

	// Token: 0x0400A514 RID: 42260
	private static readonly IntPtr NativeMethodInfoPtr_SetCornerRoundness3D_Public_Void_Boolean_0;

	// Token: 0x0400A515 RID: 42261
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_2;

	// Token: 0x0400A516 RID: 42262
	private static readonly IntPtr NativeMethodInfoPtr_GetOffsetForPitchPositionValue_Public_Single_Single_0;

	// Token: 0x0400A517 RID: 42263
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_PDM_0;

	// Token: 0x0400A518 RID: 42264
	private static readonly IntPtr NativeMethodInfoPtr_CreateGlowMeshes_Public_Void_0;

	// Token: 0x0400A519 RID: 42265
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_3;

	// Token: 0x0400A51A RID: 42266
	private static readonly IntPtr NativeMethodInfoPtr_WorldToPixel_Public_Single_0;

	// Token: 0x0400A51B RID: 42267
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteLabelPosition_Public_Void_GameObject_Note_0;

	// Token: 0x0400A51C RID: 42268
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_1;

	// Token: 0x0400A51D RID: 42269
	private static readonly IntPtr NativeMethodInfoPtr_CreateNoteSnapshotTexture_Public_Void_0;

	// Token: 0x0400A51E RID: 42270
	private static readonly IntPtr NativeMethodInfoPtr_ReshapeMesh_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_0;

	// Token: 0x0400A51F RID: 42271
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_4;

	// Token: 0x0400A520 RID: 42272
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1;

	// Token: 0x0400A521 RID: 42273
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_2;

	// Token: 0x0400A522 RID: 42274
	private static readonly IntPtr NativeMethodInfoPtr_NoteColorWithDarkness_Public_Color_Color_1;

	// Token: 0x0400A523 RID: 42275
	private static readonly IntPtr NativeMethodInfoPtr_GetNotePositionUnscaled_Public_Single_Single_Boolean_Boolean_0;

	// Token: 0x0400A524 RID: 42276
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x0400A525 RID: 42277
	private static readonly IntPtr NativeMethodInfoPtr_UpdateNoteOutline_Public_Void_GameObject_Note_0;

	// Token: 0x0400A526 RID: 42278
	private static readonly IntPtr NativeMethodInfoPtr_GetNotePosition_Public_Single_Single_Boolean_Boolean_Boolean_0;

	// Token: 0x0400A527 RID: 42279
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_2;

	// Token: 0x0400A528 RID: 42280
	private static readonly IntPtr NativeMethodInfoPtr_Update3DNoteSetup_Public_Void_0;

	// Token: 0x0400A529 RID: 42281
	private static readonly IntPtr NativeMethodInfoPtr_RemoveActiveNotesNotInSustain_Public_Void_Boolean_Boolean_Boolean_0;

	// Token: 0x0400A52A RID: 42282
	private static readonly IntPtr NativeMethodInfoPtr_GetSmallestXOnMeshInnerEdge_Public_Single_Il2CppStructArray_1_Vector3_Single_0;

	// Token: 0x0400A52B RID: 42283
	private static readonly IntPtr NativeMethodInfoPtr_UseStencilNotes_Public_Boolean_2;

	// Token: 0x0400A52C RID: 42284
	private static readonly IntPtr NativeMethodInfoPtr_UpdateBoxCollider_Public_Void_Note_0;

	// Token: 0x0400A52D RID: 42285
	private static readonly IntPtr NativeMethodInfoPtr_GetVelocityColor_Public_Color_Single_Boolean_0;

	// Token: 0x0400A52E RID: 42286
	private static readonly IntPtr NativeMethodInfoPtr_FeatherTexturePixels_Public_Void_Il2CppStructArray_1_Color32_Boolean_0;

	// Token: 0x0400A52F RID: 42287
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_1;

	// Token: 0x0400A530 RID: 42288
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x0400A531 RID: 42289
	private static readonly IntPtr NativeMethodInfoPtr_GetNotePositionForAlign_Public_Single_Single_Boolean_0;

	// Token: 0x0400A532 RID: 42290
	private static readonly IntPtr NativeMethodInfoPtr_DrawMIDITrack_Public_Void_GameObject_Single_Single_Single_Single_0;

	// Token: 0x0400A533 RID: 42291
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_PDM_2;

	// Token: 0x0400A534 RID: 42292
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_2;

	// Token: 0x0400A535 RID: 42293
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_3;

	// Token: 0x0400A536 RID: 42294
	private static readonly IntPtr NativeMethodInfoPtr_IsBlackKey_Public_Single_Single_0;

	// Token: 0x0400A537 RID: 42295
	private static readonly IntPtr NativeMethodInfoPtr_AnimateNotes_Public_Void_0;

	// Token: 0x0400A538 RID: 42296
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_0;

	// Token: 0x0400A539 RID: 42297
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x0400A53A RID: 42298
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Mesh_Rect_Boolean_PDM_0;

	// Token: 0x0400A53B RID: 42299
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_5;

	// Token: 0x0400A53C RID: 42300
	private static readonly IntPtr NativeMethodInfoPtr_AnimateNote_Public_Void_GameObject_0;

	// Token: 0x0400A53D RID: 42301
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteBumpScale_Public_Void_Note_Boolean_0;

	// Token: 0x0400A53E RID: 42302
	private static readonly IntPtr NativeMethodInfoPtr_SetEdgeWidthToUse_Public_Void_0;

	// Token: 0x0400A53F RID: 42303
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2;

	// Token: 0x0400A540 RID: 42304
	private static readonly IntPtr NativeMethodInfoPtr_IsCircleNote_Public_Boolean_2;

	// Token: 0x0400A541 RID: 42305
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x0400A542 RID: 42306
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

	// Token: 0x0400A543 RID: 42307
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Mesh_Single_Single_PDM_1;

	// Token: 0x0400A544 RID: 42308
	private static readonly IntPtr NativeMethodInfoPtr_DrawNote_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Int32_Int32_Int32_0;

	// Token: 0x0400A545 RID: 42309
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_NoteAnimation_PDM_0;

	// Token: 0x0400A546 RID: 42310
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_1;

	// Token: 0x0400A547 RID: 42311
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_PDM_1;

	// Token: 0x0400A548 RID: 42312
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteToNotActive_Public_Void_Note_Boolean_0;

	// Token: 0x0400A549 RID: 42313
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_PDM_4;

	// Token: 0x0400A54A RID: 42314
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Il2CppStructArray_1_Vector3_Single_PDM_0;

	// Token: 0x0400A54B RID: 42315
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Int32_Int32_Int32_PDM_0;

	// Token: 0x0400A54C RID: 42316
	private static readonly IntPtr NativeMethodInfoPtr_FeatherTexturePixelEdges_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_0;

	// Token: 0x0400A54D RID: 42317
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_6;

	// Token: 0x0400A54E RID: 42318
	private static readonly IntPtr NativeMethodInfoPtr_RedrawLiveNote_Public_Void_GameObject_0;

	// Token: 0x0400A54F RID: 42319
	private static readonly IntPtr NativeMethodInfoPtr_DestroyNote_Public_Void_GameObject_Note_0;

	// Token: 0x0400A550 RID: 42320
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Note_PDM_1;

	// Token: 0x0400A551 RID: 42321
	private static readonly IntPtr NativeMethodInfoPtr_CreateOutlineMesh_Public_Void_0;

	// Token: 0x0400A552 RID: 42322
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteUVOffset_Public_Void_Note_Boolean_Boolean_Boolean_0;

	// Token: 0x0400A553 RID: 42323
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Mesh_Rect_Boolean_PDM_1;

	// Token: 0x0400A554 RID: 42324
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_1;

	// Token: 0x0400A555 RID: 42325
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_7;

	// Token: 0x0400A556 RID: 42326
	private static readonly IntPtr NativeMethodInfoPtr_RemoveAllNotes_Public_Void_0;

	// Token: 0x0400A557 RID: 42327
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Note_Boolean_PDM_0;

	// Token: 0x0400A558 RID: 42328
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

	// Token: 0x0400A559 RID: 42329
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Note_Single_Single_Int32_Boolean_Boolean_PDM_0;

	// Token: 0x0400A55A RID: 42330
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Int32_Single_Boolean_PDM_0;

	// Token: 0x0400A55B RID: 42331
	private static readonly IntPtr NativeMethodInfoPtr_GetWhiteKeyNoteWidth_Public_Single_0;

	// Token: 0x0400A55C RID: 42332
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x0400A55D RID: 42333
	private static readonly IntPtr NativeMethodInfoPtr_GetCreateOutlineSprite_Public_Boolean_2;

	// Token: 0x0400A55E RID: 42334
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x0400A55F RID: 42335
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_NoteAnimation_PDM_2;

	// Token: 0x0400A560 RID: 42336
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_8;

	// Token: 0x0400A561 RID: 42337
	private static readonly IntPtr NativeMethodInfoPtr_SetGravitySpeed_Public_Void_0;

	// Token: 0x0400A562 RID: 42338
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Color_GameObject_PDM_1;

	// Token: 0x0400A563 RID: 42339
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x0400A564 RID: 42340
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

	// Token: 0x0400A565 RID: 42341
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_Boolean_PDM_0;

	// Token: 0x0400A566 RID: 42342
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Color32_Il2CppStructArray_1_Color32_Int32_PDM_1;

	// Token: 0x0400A567 RID: 42343
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

	// Token: 0x0400A568 RID: 42344
	private static readonly IntPtr NativeMethodInfoPtr_CreateRoundedRectMesh_Public_Mesh_Rect_Boolean_0;

	// Token: 0x0400A569 RID: 42345
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

	// Token: 0x0400A56A RID: 42346
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Single_Boolean_Boolean_PDM_1;

	// Token: 0x0400A56B RID: 42347
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_3;

	// Token: 0x0400A56C RID: 42348
	private static readonly IntPtr NativeMethodInfoPtr_GetHorizontalLeftBoundary_Public_Single_0;

	// Token: 0x0400A56D RID: 42349
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteSizeFactor_Public_Void_0;

	// Token: 0x0400A56E RID: 42350
	private static readonly IntPtr NativeMethodInfoPtr_DrawNoteForTrack_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_GameObject_Single_Single_Single_Single_Single_0;

	// Token: 0x0400A56F RID: 42351
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_0;

	// Token: 0x0400A570 RID: 42352
	private static readonly IntPtr NativeMethodInfoPtr_CreateOutlineTexture_Public_Void_0;

	// Token: 0x0400A571 RID: 42353
	private static readonly IntPtr NativeMethodInfoPtr_RestoreSelection_Public_Void_List_1_Note_0;

	// Token: 0x0400A572 RID: 42354
	private static readonly IntPtr NativeMethodInfoPtr_DeselectAllNotes_Public_Void_0;

	// Token: 0x0400A573 RID: 42355
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_Single_Single_Single_Single_PDM_1;

	// Token: 0x0400A574 RID: 42356
	private static readonly IntPtr NativeMethodInfoPtr_CheckNoteWidthAgainstVariables_Public_Void_Boolean_0;

	// Token: 0x0400A575 RID: 42357
	private static readonly IntPtr NativeMethodInfoPtr_GetOffsetRand_Public_Single_0;

	// Token: 0x0400A576 RID: 42358
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_GameObject_PDM_2;

	// Token: 0x0400A577 RID: 42359
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_set_Void_NoteAnimation_PDM_0;

	// Token: 0x0400A578 RID: 42360
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Int32_Single_PDM_4;

	// Token: 0x0400A579 RID: 42361
	private static readonly IntPtr NativeMethodInfoPtr_PixelToWorld_Public_Single_0;

	// Token: 0x0400A57A RID: 42362
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_PDM_2;

	// Token: 0x0400A57B RID: 42363
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_2;

	// Token: 0x0400A57C RID: 42364
	private static readonly IntPtr NativeMethodInfoPtr_GetTextureReflectionOn_Public_Boolean_2;

	// Token: 0x0400A57D RID: 42365
	private static readonly IntPtr NativeMethodInfoPtr_GetSimpleDraw_Public_Boolean_2;

	// Token: 0x0400A57E RID: 42366
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Color_Int32_Single_Boolean_PDM_1;

	// Token: 0x0400A57F RID: 42367
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Note_PDM_2;

	// Token: 0x0400A580 RID: 42368
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_1;

	// Token: 0x0400A581 RID: 42369
	private static readonly IntPtr NativeMethodInfoPtr_UpdateNoteDimensions_Public_IEnumerator_Boolean_Boolean_0;

	// Token: 0x0400A582 RID: 42370
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x0400A583 RID: 42371
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Il2CppStructArray_1_Vector3_Boolean_PDM_1;

	// Token: 0x0400A584 RID: 42372
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Mesh_Single_Single_Il2CppStructArray_1_Vector3_Boolean_Boolean_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Vector3_Il2CppStructArray_1_Vector4_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Vector2_PDM_0;

	// Token: 0x0400A585 RID: 42373
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_NoteAnimation_0;

	// Token: 0x02000459 RID: 1113
	[ObfuscatedName("NoteAnimation/IDDCBIFFFNK")]
	public sealed class ObjectNPrivateSealedNoSitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600CC0D RID: 52237 RVA: 0x0043796C File Offset: 0x00435B6C
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600CC0E RID: 52238 RVA: 0x004379BC File Offset: 0x00435BBC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedNoSitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CC0F RID: 52239 RVA: 0x00437A08 File Offset: 0x00435C08
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedNoSitiUnique()
		{
			Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "IDDCBIFFFNK");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>.NativeClassPtr);
			NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>.NativeClassPtr, "<>4__this");
			NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>.NativeClassPtr, "timeWaitStarted");
			NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>.NativeClassPtr, 100695639);
			NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>.NativeClassPtr, 100695640);
		}

		// Token: 0x0600CC10 RID: 52240 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedNoSitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002749 RID: 10057
		// (get) Token: 0x0600CC11 RID: 52241 RVA: 0x00437A84 File Offset: 0x00435C84
		// (set) Token: 0x0600CC12 RID: 52242 RVA: 0x00437AB8 File Offset: 0x00435CB8
		public unsafe NoteAnimation field_Public_NoteAnimation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700274A RID: 10058
		// (get) Token: 0x0600CC13 RID: 52243 RVA: 0x00437AE0 File Offset: 0x00435CE0
		// (set) Token: 0x0600CC14 RID: 52244 RVA: 0x00437B08 File Offset: 0x00435D08
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoSitiUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x0400A586 RID: 42374
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_NoteAnimation_0;

		// Token: 0x0400A587 RID: 42375
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x0400A588 RID: 42376
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x0400A589 RID: 42377
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200045A RID: 1114
	[ObfuscatedName("NoteAnimation/DEMEHBAFMOK")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600CC15 RID: 52245 RVA: 0x00437B2C File Offset: 0x00435D2C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600CC16 RID: 52246 RVA: 0x00437B8C File Offset: 0x00435D8C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CC17 RID: 52247 RVA: 0x00437BD0 File Offset: 0x00435DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 476837, XrefRangeEnd = 476955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17002751 RID: 10065
		// (get) Token: 0x0600CC18 RID: 52248 RVA: 0x00437C20 File Offset: 0x00435E20
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600CC19 RID: 52249 RVA: 0x00437C78 File Offset: 0x00435E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 476955, XrefRangeEnd = 476961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17002752 RID: 10066
		// (get) Token: 0x0600CC1A RID: 52250 RVA: 0x00437CBC File Offset: 0x00435EBC
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600CC1B RID: 52251 RVA: 0x00437D14 File Offset: 0x00435F14
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique()
		{
			Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DEMEHBAFMOK");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, "<>1__state");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, "<>2__current");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, "<>4__this");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, "<>8__1");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_Redraw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, "Redraw");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_ReopenNoteSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, "ReopenNoteSettings");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, 100695641);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, 100695642);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, 100695643);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, 100695644);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, 100695645);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique>.NativeClassPtr, 100695646);
		}

		// Token: 0x0600CC1C RID: 52252 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700274B RID: 10059
		// (get) Token: 0x0600CC1D RID: 52253 RVA: 0x00437E30 File Offset: 0x00436030
		// (set) Token: 0x0600CC1E RID: 52254 RVA: 0x00437E58 File Offset: 0x00436058
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700274C RID: 10060
		// (get) Token: 0x0600CC1F RID: 52255 RVA: 0x00437E7C File Offset: 0x0043607C
		// (set) Token: 0x0600CC20 RID: 52256 RVA: 0x00437EB0 File Offset: 0x004360B0
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700274D RID: 10061
		// (get) Token: 0x0600CC21 RID: 52257 RVA: 0x00437ED8 File Offset: 0x004360D8
		// (set) Token: 0x0600CC22 RID: 52258 RVA: 0x00437F0C File Offset: 0x0043610C
		public unsafe NoteAnimation field_Public_NoteAnimation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700274E RID: 10062
		// (get) Token: 0x0600CC23 RID: 52259 RVA: 0x00437F34 File Offset: 0x00436134
		// (set) Token: 0x0600CC24 RID: 52260 RVA: 0x00437F68 File Offset: 0x00436168
		public unsafe NoteAnimation.ObjectNPrivateSealedNoSitiUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation.ObjectNPrivateSealedNoSitiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700274F RID: 10063
		// (get) Token: 0x0600CC25 RID: 52261 RVA: 0x00437F90 File Offset: 0x00436190
		// (set) Token: 0x0600CC26 RID: 52262 RVA: 0x00437FB8 File Offset: 0x004361B8
		public unsafe bool Redraw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_Redraw);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_Redraw)) = value;
			}
		}

		// Token: 0x17002750 RID: 10064
		// (get) Token: 0x0600CC27 RID: 52263 RVA: 0x00437FDC File Offset: 0x004361DC
		// (set) Token: 0x0600CC28 RID: 52264 RVA: 0x00438004 File Offset: 0x00436204
		public unsafe bool ReopenNoteSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_ReopenNoteSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoBoObReBoReObObUnique.NativeFieldInfoPtr_ReopenNoteSettings)) = value;
			}
		}

		// Token: 0x0400A58A RID: 42378
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400A58B RID: 42379
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400A58C RID: 42380
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_NoteAnimation_0;

		// Token: 0x0400A58D RID: 42381
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x0400A58E RID: 42382
		private static readonly IntPtr NativeFieldInfoPtr_Redraw;

		// Token: 0x0400A58F RID: 42383
		private static readonly IntPtr NativeFieldInfoPtr_ReopenNoteSettings;

		// Token: 0x0400A590 RID: 42384
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400A591 RID: 42385
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400A592 RID: 42386
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400A593 RID: 42387
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400A594 RID: 42388
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400A595 RID: 42389
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200045B RID: 1115
	[ObfuscatedName("NoteAnimation/LJCOFKOAGON")]
	public sealed class ObjectNPrivateSealedNoInloUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600CC29 RID: 52265 RVA: 0x00438028 File Offset: 0x00436228
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedNoInloUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoInloUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CC2A RID: 52266 RVA: 0x00438074 File Offset: 0x00436274
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600CC2B RID: 52267 RVA: 0x004380C4 File Offset: 0x004362C4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedNoInloUnique()
		{
			Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoInloUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "LJCOFKOAGON");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoInloUnique>.NativeClassPtr);
			NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoInloUnique>.NativeClassPtr, "<>4__this");
			NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeFieldInfoPtr_localRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoInloUnique>.NativeClassPtr, "localRequest");
			NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoInloUnique>.NativeClassPtr, 100695647);
			NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedNoInloUnique>.NativeClassPtr, 100695648);
		}

		// Token: 0x0600CC2C RID: 52268 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedNoInloUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002753 RID: 10067
		// (get) Token: 0x0600CC2D RID: 52269 RVA: 0x00438140 File Offset: 0x00436340
		// (set) Token: 0x0600CC2E RID: 52270 RVA: 0x00438174 File Offset: 0x00436374
		public unsafe NoteAnimation field_Public_NoteAnimation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002754 RID: 10068
		// (get) Token: 0x0600CC2F RID: 52271 RVA: 0x0043819C File Offset: 0x0043639C
		// (set) Token: 0x0600CC30 RID: 52272 RVA: 0x004381C4 File Offset: 0x004363C4
		public unsafe int localRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeFieldInfoPtr_localRequest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedNoInloUnique.NativeFieldInfoPtr_localRequest)) = value;
			}
		}

		// Token: 0x0400A596 RID: 42390
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_NoteAnimation_0;

		// Token: 0x0400A597 RID: 42391
		private static readonly IntPtr NativeFieldInfoPtr_localRequest;

		// Token: 0x0400A598 RID: 42392
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400A599 RID: 42393
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x0200045C RID: 1116
	[ObfuscatedName("NoteAnimation/DNECJDNBBDJ")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600CC31 RID: 52273 RVA: 0x004381E8 File Offset: 0x004363E8
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600CC32 RID: 52274 RVA: 0x00438248 File Offset: 0x00436448
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CC33 RID: 52275 RVA: 0x0043828C File Offset: 0x0043648C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 476961, XrefRangeEnd = 477362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17002759 RID: 10073
		// (get) Token: 0x0600CC34 RID: 52276 RVA: 0x004382DC File Offset: 0x004364DC
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600CC35 RID: 52277 RVA: 0x00438334 File Offset: 0x00436534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 477362, XrefRangeEnd = 477368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700275A RID: 10074
		// (get) Token: 0x0600CC36 RID: 52278 RVA: 0x00438378 File Offset: 0x00436578
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600CC37 RID: 52279 RVA: 0x004383D0 File Offset: 0x004365D0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique()
		{
			Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NoteAnimation>.NativeClassPtr, "DNECJDNBBDJ");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, "<>1__state");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, "<>2__current");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, "<>4__this");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, "<>8__1");
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, 100695649);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, 100695650);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, 100695651);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, 100695652);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, 100695653);
			NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique>.NativeClassPtr, 100695654);
		}

		// Token: 0x0600CC38 RID: 52280 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002755 RID: 10069
		// (get) Token: 0x0600CC39 RID: 52281 RVA: 0x004384C4 File Offset: 0x004366C4
		// (set) Token: 0x0600CC3A RID: 52282 RVA: 0x004384EC File Offset: 0x004366EC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17002756 RID: 10070
		// (get) Token: 0x0600CC3B RID: 52283 RVA: 0x00438510 File Offset: 0x00436710
		// (set) Token: 0x0600CC3C RID: 52284 RVA: 0x00438544 File Offset: 0x00436744
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002757 RID: 10071
		// (get) Token: 0x0600CC3D RID: 52285 RVA: 0x0043856C File Offset: 0x0043676C
		// (set) Token: 0x0600CC3E RID: 52286 RVA: 0x004385A0 File Offset: 0x004367A0
		public unsafe NoteAnimation field_Public_NoteAnimation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr_field_Public_NoteAnimation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002758 RID: 10072
		// (get) Token: 0x0600CC3F RID: 52287 RVA: 0x004385C8 File Offset: 0x004367C8
		// (set) Token: 0x0600CC40 RID: 52288 RVA: 0x004385FC File Offset: 0x004367FC
		public unsafe NoteAnimation.ObjectNPrivateSealedNoInloUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation.ObjectNPrivateSealedNoInloUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteAnimation.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObNoObObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A59A RID: 42394
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400A59B RID: 42395
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400A59C RID: 42396
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_NoteAnimation_0;

		// Token: 0x0400A59D RID: 42397
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x0400A59E RID: 42398
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400A59F RID: 42399
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400A5A0 RID: 42400
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400A5A1 RID: 42401
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400A5A2 RID: 42402
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400A5A3 RID: 42403
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
