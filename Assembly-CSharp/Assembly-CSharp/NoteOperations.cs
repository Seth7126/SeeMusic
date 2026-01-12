using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x02000146 RID: 326
public class NoteOperations : MonoBehaviour
{
	// Token: 0x06003E47 RID: 15943 RVA: 0x0014F540 File Offset: 0x0014D740
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151142, RefRangeEnd = 151146, XrefRangeStart = 151124, XrefRangeEnd = 151142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeleteAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_DeleteAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E48 RID: 15944 RVA: 0x0014F584 File Offset: 0x0014D784
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151146, XrefRangeEnd = 151166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMouseDown()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_OnMouseDown_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E49 RID: 15945 RVA: 0x0014F5C8 File Offset: 0x0014D7C8
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151175, RefRangeEnd = 151179, XrefRangeStart = 151166, XrefRangeEnd = 151175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UndoAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_UndoAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E4A RID: 15946 RVA: 0x0014F60C File Offset: 0x0014D80C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151232, RefRangeEnd = 151233, XrefRangeStart = 151179, XrefRangeEnd = 151232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E4B RID: 15947 RVA: 0x0014F650 File Offset: 0x0014D850
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151233, XrefRangeEnd = 151252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetUndoState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_ResetUndoState_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E4C RID: 15948 RVA: 0x0014F694 File Offset: 0x0014D894
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E4D RID: 15949 RVA: 0x0014F6D8 File Offset: 0x0014D8D8
	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 151308, RefRangeEnd = 151327, XrefRangeStart = 151252, XrefRangeEnd = 151308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OperateOnSelectedNotes(NoteOperations.EnumNPublicSealedvaMoDrDeDrAsCh7vUnique param_1, float param_2 = 0f, int param_3 = -1, int param_4 = 0, int param_5 = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_OperateOnSelectedNotes_Public_Void_EnumNPublicSealedvaMoDrDeDrAsCh7vUnique_Single_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E4E RID: 15950 RVA: 0x0014F778 File Offset: 0x0014D978
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151327, XrefRangeEnd = 151330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartNoteSelectionDrag()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_StartNoteSelectionDrag_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E4F RID: 15951 RVA: 0x0014F7BC File Offset: 0x0014D9BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151330, XrefRangeEnd = 151334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetUndoFilename()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_GetUndoFilename_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06003E50 RID: 15952 RVA: 0x0014F808 File Offset: 0x0014DA08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151334, XrefRangeEnd = 151338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06003E51 RID: 15953 RVA: 0x0014F854 File Offset: 0x0014DA54
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151346, RefRangeEnd = 151347, XrefRangeStart = 151338, XrefRangeEnd = 151346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E52 RID: 15954 RVA: 0x0014F898 File Offset: 0x0014DA98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151347, XrefRangeEnd = 151365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E53 RID: 15955 RVA: 0x0014F8DC File Offset: 0x0014DADC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151379, RefRangeEnd = 151383, XrefRangeStart = 151365, XrefRangeEnd = 151379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RestoreUndoState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_RestoreUndoState_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E54 RID: 15956 RVA: 0x0014F920 File Offset: 0x0014DB20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151383, XrefRangeEnd = 151410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NoteOperations()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr__ctor_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000C16 RID: 3094
	// (get) Token: 0x06003E75 RID: 15989 RVA: 0x00150460 File Offset: 0x0014E660
	// (set) Token: 0x06003E55 RID: 15957 RVA: 0x0014F96C File Offset: 0x0014DB6C
	public unsafe static NoteOperations prop_NoteOperations_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151984, XrefRangeEnd = 151986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_get_Instance_Public_Static_get_NoteOperations_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NoteOperations>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151410, XrefRangeEnd = 151414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Private_Static_set_Void_NoteOperations_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003E56 RID: 15958 RVA: 0x0014F9B8 File Offset: 0x0014DBB8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 151416, RefRangeEnd = 151418, XrefRangeStart = 151414, XrefRangeEnd = 151416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateNoteEvents(int param_1, Object2PublicObBKEKObInKGEDInCGInUnique param_2, float param_3, float param_4, int param_5 = -1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_UpdateNoteEvents_Public_Void_Int32_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E57 RID: 15959 RVA: 0x0014FA60 File Offset: 0x0014DC60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151418, XrefRangeEnd = 151421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E58 RID: 15960 RVA: 0x0014FAA4 File Offset: 0x0014DCA4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151457, RefRangeEnd = 151458, XrefRangeStart = 151421, XrefRangeEnd = 151457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTrackButtons()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_UpdateTrackButtons_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E59 RID: 15961 RVA: 0x0014FAE8 File Offset: 0x0014DCE8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 151472, RefRangeEnd = 151475, XrefRangeStart = 151458, XrefRangeEnd = 151472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool InSavedSelection(Object2PublicObBKEKObInKGEDInCGInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_InSavedSelection_Public_Boolean_Object2PublicObBKEKObInKGEDInCGInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003E5A RID: 15962 RVA: 0x0014FB50 File Offset: 0x0014DD50
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E5B RID: 15963 RVA: 0x0014FB94 File Offset: 0x0014DD94
	[CallerCount(0)]
	public unsafe float PianoRollToEventTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_PianoRollToEventTime_Public_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003E5C RID: 15964 RVA: 0x0014FBE4 File Offset: 0x0014DDE4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151484, RefRangeEnd = 151485, XrefRangeStart = 151475, XrefRangeEnd = 151484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E5D RID: 15965 RVA: 0x0014FC28 File Offset: 0x0014DE28
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 151497, RefRangeEnd = 151504, XrefRangeStart = 151485, XrefRangeEnd = 151497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTracksInSelection(List<Note> param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_UpdateTracksInSelection_Public_Void_List_1_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003E5E RID: 15966 RVA: 0x0014FC84 File Offset: 0x0014DE84
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 151514, RefRangeEnd = 151520, XrefRangeStart = 151504, XrefRangeEnd = 151514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RedoAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_RedoAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E5F RID: 15967 RVA: 0x0014FCC8 File Offset: 0x0014DEC8
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151539, RefRangeEnd = 151543, XrefRangeStart = 151520, XrefRangeEnd = 151539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateAverageVelocity(List<Note> param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_UpdateAverageVelocity_Public_Void_List_1_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003E60 RID: 15968 RVA: 0x0014FD24 File Offset: 0x0014DF24
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 151550, RefRangeEnd = 151552, XrefRangeStart = 151543, XrefRangeEnd = 151550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddNoteDrag()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_AddNoteDrag_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E61 RID: 15969 RVA: 0x0014FD68 File Offset: 0x0014DF68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151552, XrefRangeEnd = 151564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E62 RID: 15970 RVA: 0x0014FDAC File Offset: 0x0014DFAC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151570, RefRangeEnd = 151571, XrefRangeStart = 151564, XrefRangeEnd = 151570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetUndoFilePath()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_GetUndoFilePath_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06003E63 RID: 15971 RVA: 0x0014FDF8 File Offset: 0x0014DFF8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 151583, RefRangeEnd = 151586, XrefRangeStart = 151571, XrefRangeEnd = 151583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CalculatePhysicalSpeedForWholePiece()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_CalculatePhysicalSpeedForWholePiece_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E64 RID: 15972 RVA: 0x0014FE3C File Offset: 0x0014E03C
	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 151589, RefRangeEnd = 151608, XrefRangeStart = 151586, XrefRangeEnd = 151589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SelectionUpdated()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_SelectionUpdated_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E65 RID: 15973 RVA: 0x0014FE80 File Offset: 0x0014E080
	[CallerCount(0)]
	public unsafe float Method_Public_Single_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003E66 RID: 15974 RVA: 0x0014FED0 File Offset: 0x0014E0D0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 151620, RefRangeEnd = 151622, XrefRangeStart = 151608, XrefRangeEnd = 151620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetEditorZoom()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_SetEditorZoom_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E67 RID: 15975 RVA: 0x0014FF14 File Offset: 0x0014E114
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151644, RefRangeEnd = 151645, XrefRangeStart = 151622, XrefRangeEnd = 151644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E68 RID: 15976 RVA: 0x0014FF58 File Offset: 0x0014E158
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151645, XrefRangeEnd = 151649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E69 RID: 15977 RVA: 0x0014FF9C File Offset: 0x0014E19C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151663, RefRangeEnd = 151667, XrefRangeStart = 151649, XrefRangeEnd = 151663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int PosToPitch()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_PosToPitch_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003E6A RID: 15978 RVA: 0x0014FFEC File Offset: 0x0014E1EC
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 151677, RefRangeEnd = 151684, XrefRangeStart = 151667, XrefRangeEnd = 151677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNoteEventTime(int param_1, int param_2, float param_3 = -1f, float param_4 = -1f)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_SetNoteEventTime_Public_Void_Int32_Int32_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E6B RID: 15979 RVA: 0x0015007C File Offset: 0x0014E27C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151684, XrefRangeEnd = 151686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateEvents(Object2PublicObBKEKObInKGEDInCGInUnique param_1, float param_2, float param_3, MidiSequencer param_4, int param_5 = -1)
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
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_UpdateEvents_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_MidiSequencer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E6C RID: 15980 RVA: 0x00150128 File Offset: 0x0014E328
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151708, RefRangeEnd = 151709, XrefRangeStart = 151686, XrefRangeEnd = 151708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SaveSelection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_SaveSelection_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E6D RID: 15981 RVA: 0x0015016C File Offset: 0x0014E36C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 151754, RefRangeEnd = 151759, XrefRangeStart = 151709, XrefRangeEnd = 151754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddNote(int param_1, float param_2, float param_3, int param_4, int param_5, int param_6 = 100, bool param_7 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_7;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_AddNote_Public_Void_Int32_Single_Single_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E6E RID: 15982 RVA: 0x00150234 File Offset: 0x0014E434
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151759, XrefRangeEnd = 151809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PrintNote(Note param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_PrintNote_Public_Void_Note_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E6F RID: 15983 RVA: 0x001502A8 File Offset: 0x0014E4A8
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151818, RefRangeEnd = 151822, XrefRangeStart = 151809, XrefRangeEnd = 151818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Private_Boolean_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003E70 RID: 15984 RVA: 0x001502F8 File Offset: 0x0014E4F8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151838, RefRangeEnd = 151839, XrefRangeStart = 151822, XrefRangeEnd = 151838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SplitAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_SplitAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E71 RID: 15985 RVA: 0x0015033C File Offset: 0x0014E53C
	[CallerCount(23)]
	[CachedScanResults(RefRangeStart = 151856, RefRangeEnd = 151879, XrefRangeStart = 151839, XrefRangeEnd = 151856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Note> GetSelectedNotes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_GetSelectedNotes_Public_List_1_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Note>>(intPtr3) : null;
	}

	// Token: 0x06003E72 RID: 15986 RVA: 0x00150394 File Offset: 0x0014E594
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151879, XrefRangeEnd = 151897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E73 RID: 15987 RVA: 0x001503D8 File Offset: 0x0014E5D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151897, XrefRangeEnd = 151906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E74 RID: 15988 RVA: 0x0015041C File Offset: 0x0014E61C
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 151972, RefRangeEnd = 151984, XrefRangeStart = 151906, XrefRangeEnd = 151972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E76 RID: 15990 RVA: 0x001504A8 File Offset: 0x0014E6A8
	[CallerCount(18)]
	[CachedScanResults(RefRangeStart = 152050, RefRangeEnd = 152068, XrefRangeStart = 151986, XrefRangeEnd = 152050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SortAndSaveMIDI()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_SortAndSaveMIDI_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E77 RID: 15991 RVA: 0x001504EC File Offset: 0x0014E6EC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152080, RefRangeEnd = 152082, XrefRangeStart = 152068, XrefRangeEnd = 152080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AlignBeginningAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_AlignBeginningAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E78 RID: 15992 RVA: 0x00150530 File Offset: 0x0014E730
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152082, XrefRangeEnd = 152100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E79 RID: 15993 RVA: 0x00150574 File Offset: 0x0014E774
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152100, XrefRangeEnd = 152104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMouseUp()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_OnMouseUp_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E7A RID: 15994 RVA: 0x001505B8 File Offset: 0x0014E7B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152104, XrefRangeEnd = 152116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E7B RID: 15995 RVA: 0x001505FC File Offset: 0x0014E7FC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 152158, RefRangeEnd = 152162, XrefRangeStart = 152116, XrefRangeEnd = 152158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_Single_PDM_0(string param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_String_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E7C RID: 15996 RVA: 0x00150668 File Offset: 0x0014E868
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152162, XrefRangeEnd = 152164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_MidiSequencer_Int32_PDM_0(Object2PublicObBKEKObInKGEDInCGInUnique param_1, float param_2, float param_3, MidiSequencer param_4, int param_5 = -1)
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
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_MidiSequencer_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E7D RID: 15997 RVA: 0x00150714 File Offset: 0x0014E914
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152164, XrefRangeEnd = 152183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_List_1_Note_PDM_0(List<Note> param_1 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_List_1_Note_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003E7E RID: 15998 RVA: 0x00150770 File Offset: 0x0014E970
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152183, XrefRangeEnd = 152195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E7F RID: 15999 RVA: 0x001507B4 File Offset: 0x0014E9B4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152294, RefRangeEnd = 152296, XrefRangeStart = 152195, XrefRangeEnd = 152294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void JoinAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_JoinAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E80 RID: 16000 RVA: 0x001507F8 File Offset: 0x0014E9F8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 152333, RefRangeEnd = 152336, XrefRangeStart = 152296, XrefRangeEnd = 152333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateMIDIUndoState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_CreateMIDIUndoState_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E81 RID: 16001 RVA: 0x0015083C File Offset: 0x0014EA3C
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 152359, RefRangeEnd = 152365, XrefRangeStart = 152336, XrefRangeEnd = 152359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CutAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_CutAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E82 RID: 16002 RVA: 0x00150880 File Offset: 0x0014EA80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E83 RID: 16003 RVA: 0x001508C4 File Offset: 0x0014EAC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152365, XrefRangeEnd = 152369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddMouseNote()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_AddMouseNote_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E84 RID: 16004 RVA: 0x00150908 File Offset: 0x0014EB08
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 152387, RefRangeEnd = 152388, XrefRangeStart = 152369, XrefRangeEnd = 152387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RestoreSavedSelection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_RestoreSavedSelection_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E85 RID: 16005 RVA: 0x0015094C File Offset: 0x0014EB4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152388, XrefRangeEnd = 152404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E86 RID: 16006 RVA: 0x00150990 File Offset: 0x0014EB90
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 152454, RefRangeEnd = 152455, XrefRangeStart = 152404, XrefRangeEnd = 152454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteSelectionDragAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_NoteSelectionDragAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E87 RID: 16007 RVA: 0x001509D4 File Offset: 0x0014EBD4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152473, RefRangeEnd = 152475, XrefRangeStart = 152455, XrefRangeEnd = 152473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E88 RID: 16008 RVA: 0x00150A18 File Offset: 0x0014EC18
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 152495, RefRangeEnd = 152500, XrefRangeStart = 152475, XrefRangeEnd = 152495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float PosToTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_PosToTime_Public_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003E89 RID: 16009 RVA: 0x00150A68 File Offset: 0x0014EC68
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 152531, RefRangeEnd = 152535, XrefRangeStart = 152500, XrefRangeEnd = 152531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteDragEdgeOperation(string param_1, float param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_NoteDragEdgeOperation_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E8A RID: 16010 RVA: 0x00150AD4 File Offset: 0x0014ECD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152535, XrefRangeEnd = 152538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMouseDrag()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_OnMouseDrag_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E8B RID: 16011 RVA: 0x00150B18 File Offset: 0x0014ED18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152538, XrefRangeEnd = 152551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMouseUpAsButton()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_OnMouseUpAsButton_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E8C RID: 16012 RVA: 0x00150B5C File Offset: 0x0014ED5C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 152569, RefRangeEnd = 152571, XrefRangeStart = 152551, XrefRangeEnd = 152569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AlignEndAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_AlignEndAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E8D RID: 16013 RVA: 0x00150BA0 File Offset: 0x0014EDA0
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 152582, RefRangeEnd = 152585, XrefRangeStart = 152571, XrefRangeEnd = 152582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CopyAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_CopyAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E8E RID: 16014 RVA: 0x00150BE4 File Offset: 0x0014EDE4
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 152606, RefRangeEnd = 152609, XrefRangeStart = 152585, XrefRangeEnd = 152606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PasteAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_PasteAction_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003E8F RID: 16015 RVA: 0x00150C28 File Offset: 0x0014EE28
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 152684, RefRangeEnd = 152688, XrefRangeStart = 152609, XrefRangeEnd = 152684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeleteNoteEvents(List<Note> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_DeleteNoteEvents_Public_Void_List_1_Note_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003E90 RID: 16016 RVA: 0x00150C84 File Offset: 0x0014EE84
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 152688, XrefRangeEnd = 152690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NoteOperations Method_Public_Static_NoteOperations_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOperations.NativeMethodInfoPtr_Method_Public_Static_NoteOperations_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<NoteOperations>(intPtr3) : null;
	}

	// Token: 0x06003E91 RID: 16017 RVA: 0x00150CCC File Offset: 0x0014EECC
	// Note: this type is marked as 'beforefieldinit'.
	static NoteOperations()
	{
		Il2CppClassPointerStore<NoteOperations>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NoteOperations");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr);
		NoteOperations.NativeFieldInfoPtr_field_Private_Static_NoteOperations_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "JOHCOGCAEAK");
		NoteOperations.NativeFieldInfoPtr_field_Private_Static_NoteOperations_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "<HOLNFGBMPDC>k__BackingField");
		NoteOperations.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "SceneSingleton");
		NoteOperations.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "MIDIControl");
		NoteOperations.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "UIManager");
		NoteOperations.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "KeyboardAnimation");
		NoteOperations.NativeFieldInfoPtr_ParticleAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "ParticleAnimation");
		NoteOperations.NativeFieldInfoPtr_NoteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "NoteAnimation");
		NoteOperations.NativeFieldInfoPtr_notes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "notes");
		NoteOperations.NativeFieldInfoPtr_MIDIEditorCollider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "MIDIEditorCollider");
		NoteOperations.NativeFieldInfoPtr_SelectionBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "SelectionBox");
		NoteOperations.NativeFieldInfoPtr_IsAddingNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "IsAddingNote");
		NoteOperations.NativeFieldInfoPtr_field_Private_List_1_Note_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "NCFPHEINGAP");
		NoteOperations.NativeFieldInfoPtr_TimeBarTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "TimeBarTime");
		NoteOperations.NativeFieldInfoPtr_isDraggingMinimizeBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "isDraggingMinimizeBar");
		NoteOperations.NativeFieldInfoPtr_SavedSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "SavedSelection");
		NoteOperations.NativeFieldInfoPtr_SortAndSaveCall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "SortAndSaveCall");
		NoteOperations.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "KBIHBCOPCHM");
		NoteOperations.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "DKHCEMDADIE");
		NoteOperations.NativeFieldInfoPtr_field_Private_Object2PublicObBKEKObInKGEDInCGInUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "MAGEBFCIIBC");
		NoteOperations.NativeFieldInfoPtr_field_Private_Object1PublicInBBJNInEFStHHInBEDLUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "AOKOHKFAPEI");
		NoteOperations.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "NDJHEDJMABE");
		NoteOperations.NativeFieldInfoPtr_field_Private_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "PAOGILOMJOI");
		NoteOperations.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "NPPKGCJDOEL");
		NoteOperations.NativeFieldInfoPtr_field_Private_Int64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "CCGFMNKLPGA");
		NoteOperations.NativeFieldInfoPtr_TracksInSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "TracksInSelection");
		NoteOperations.NativeFieldInfoPtr_AverageVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "AverageVelocity");
		NoteOperations.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "MPNDHHDFGNG");
		NoteOperations.NativeFieldInfoPtr_SpeedForWholePiece = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "SpeedForWholePiece");
		NoteOperations.NativeFieldInfoPtr_UndoFilenames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "UndoFilenames");
		NoteOperations.NativeFieldInfoPtr_UndoCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, "UndoCurrentIndex");
		NoteOperations.NativeMethodInfoPtr_DeleteAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673359);
		NoteOperations.NativeMethodInfoPtr_OnMouseDown_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673360);
		NoteOperations.NativeMethodInfoPtr_UndoAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673361);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673362);
		NoteOperations.NativeMethodInfoPtr_ResetUndoState_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673363);
		NoteOperations.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673364);
		NoteOperations.NativeMethodInfoPtr_OperateOnSelectedNotes_Public_Void_EnumNPublicSealedvaMoDrDeDrAsCh7vUnique_Single_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673365);
		NoteOperations.NativeMethodInfoPtr_StartNoteSelectionDrag_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673366);
		NoteOperations.NativeMethodInfoPtr_GetUndoFilename_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673367);
		NoteOperations.NativeMethodInfoPtr_Method_Public_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673368);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673369);
		NoteOperations.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673370);
		NoteOperations.NativeMethodInfoPtr_RestoreUndoState_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673371);
		NoteOperations.NativeMethodInfoPtr__ctor_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673372);
		NoteOperations.NativeMethodInfoPtr_Method_Private_Static_set_Void_NoteOperations_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673373);
		NoteOperations.NativeMethodInfoPtr_UpdateNoteEvents_Public_Void_Int32_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673374);
		NoteOperations.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673375);
		NoteOperations.NativeMethodInfoPtr_UpdateTrackButtons_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673376);
		NoteOperations.NativeMethodInfoPtr_InSavedSelection_Public_Boolean_Object2PublicObBKEKObInKGEDInCGInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673377);
		NoteOperations.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673378);
		NoteOperations.NativeMethodInfoPtr_PianoRollToEventTime_Public_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673379);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673380);
		NoteOperations.NativeMethodInfoPtr_UpdateTracksInSelection_Public_Void_List_1_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673381);
		NoteOperations.NativeMethodInfoPtr_RedoAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673382);
		NoteOperations.NativeMethodInfoPtr_UpdateAverageVelocity_Public_Void_List_1_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673383);
		NoteOperations.NativeMethodInfoPtr_AddNoteDrag_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673384);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673385);
		NoteOperations.NativeMethodInfoPtr_GetUndoFilePath_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673386);
		NoteOperations.NativeMethodInfoPtr_CalculatePhysicalSpeedForWholePiece_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673387);
		NoteOperations.NativeMethodInfoPtr_SelectionUpdated_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673388);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673389);
		NoteOperations.NativeMethodInfoPtr_SetEditorZoom_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673390);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673391);
		NoteOperations.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673392);
		NoteOperations.NativeMethodInfoPtr_PosToPitch_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673393);
		NoteOperations.NativeMethodInfoPtr_SetNoteEventTime_Public_Void_Int32_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673394);
		NoteOperations.NativeMethodInfoPtr_UpdateEvents_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_MidiSequencer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673395);
		NoteOperations.NativeMethodInfoPtr_SaveSelection_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673396);
		NoteOperations.NativeMethodInfoPtr_AddNote_Public_Void_Int32_Single_Single_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673397);
		NoteOperations.NativeMethodInfoPtr_PrintNote_Public_Void_Note_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673398);
		NoteOperations.NativeMethodInfoPtr_Method_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673399);
		NoteOperations.NativeMethodInfoPtr_SplitAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673400);
		NoteOperations.NativeMethodInfoPtr_GetSelectedNotes_Public_List_1_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673401);
		NoteOperations.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673402);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673403);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673404);
		NoteOperations.NativeMethodInfoPtr_get_Instance_Public_Static_get_NoteOperations_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673405);
		NoteOperations.NativeMethodInfoPtr_SortAndSaveMIDI_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673406);
		NoteOperations.NativeMethodInfoPtr_AlignBeginningAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673407);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673408);
		NoteOperations.NativeMethodInfoPtr_OnMouseUp_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673409);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673410);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_String_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673411);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_MidiSequencer_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673412);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_List_1_Note_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673413);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673414);
		NoteOperations.NativeMethodInfoPtr_JoinAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673415);
		NoteOperations.NativeMethodInfoPtr_CreateMIDIUndoState_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673416);
		NoteOperations.NativeMethodInfoPtr_CutAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673417);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673418);
		NoteOperations.NativeMethodInfoPtr_AddMouseNote_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673419);
		NoteOperations.NativeMethodInfoPtr_RestoreSavedSelection_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673420);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673421);
		NoteOperations.NativeMethodInfoPtr_NoteSelectionDragAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673422);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673423);
		NoteOperations.NativeMethodInfoPtr_PosToTime_Public_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673424);
		NoteOperations.NativeMethodInfoPtr_NoteDragEdgeOperation_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673425);
		NoteOperations.NativeMethodInfoPtr_OnMouseDrag_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673426);
		NoteOperations.NativeMethodInfoPtr_OnMouseUpAsButton_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673427);
		NoteOperations.NativeMethodInfoPtr_AlignEndAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673428);
		NoteOperations.NativeMethodInfoPtr_CopyAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673429);
		NoteOperations.NativeMethodInfoPtr_PasteAction_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673430);
		NoteOperations.NativeMethodInfoPtr_DeleteNoteEvents_Public_Void_List_1_Note_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673431);
		NoteOperations.NativeMethodInfoPtr_Method_Public_Static_NoteOperations_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOperations>.NativeClassPtr, 100673432);
	}

	// Token: 0x06003E92 RID: 16018 RVA: 0x000057FC File Offset: 0x000039FC
	public NoteOperations(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000BF7 RID: 3063
	// (get) Token: 0x06003E93 RID: 16019 RVA: 0x00151530 File Offset: 0x0014F730
	// (set) Token: 0x06003E94 RID: 16020 RVA: 0x0015155B File Offset: 0x0014F75B
	public unsafe static NoteOperations field_Private_Static_NoteOperations_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(NoteOperations.NativeFieldInfoPtr_field_Private_Static_NoteOperations_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteOperations>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NoteOperations.NativeFieldInfoPtr_field_Private_Static_NoteOperations_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BF8 RID: 3064
	// (get) Token: 0x06003E95 RID: 16021 RVA: 0x00151570 File Offset: 0x0014F770
	// (set) Token: 0x06003E96 RID: 16022 RVA: 0x0015159B File Offset: 0x0014F79B
	public unsafe static NoteOperations field_Private_Static_NoteOperations_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(NoteOperations.NativeFieldInfoPtr_field_Private_Static_NoteOperations_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteOperations>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NoteOperations.NativeFieldInfoPtr_field_Private_Static_NoteOperations_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BF9 RID: 3065
	// (get) Token: 0x06003E97 RID: 16023 RVA: 0x001515B0 File Offset: 0x0014F7B0
	// (set) Token: 0x06003E98 RID: 16024 RVA: 0x001515E4 File Offset: 0x0014F7E4
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BFA RID: 3066
	// (get) Token: 0x06003E99 RID: 16025 RVA: 0x0015160C File Offset: 0x0014F80C
	// (set) Token: 0x06003E9A RID: 16026 RVA: 0x00151640 File Offset: 0x0014F840
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BFB RID: 3067
	// (get) Token: 0x06003E9B RID: 16027 RVA: 0x00151668 File Offset: 0x0014F868
	// (set) Token: 0x06003E9C RID: 16028 RVA: 0x0015169C File Offset: 0x0014F89C
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BFC RID: 3068
	// (get) Token: 0x06003E9D RID: 16029 RVA: 0x001516C4 File Offset: 0x0014F8C4
	// (set) Token: 0x06003E9E RID: 16030 RVA: 0x001516F8 File Offset: 0x0014F8F8
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BFD RID: 3069
	// (get) Token: 0x06003E9F RID: 16031 RVA: 0x00151720 File Offset: 0x0014F920
	// (set) Token: 0x06003EA0 RID: 16032 RVA: 0x00151754 File Offset: 0x0014F954
	public unsafe ParticleAnimation ParticleAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_ParticleAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_ParticleAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BFE RID: 3070
	// (get) Token: 0x06003EA1 RID: 16033 RVA: 0x0015177C File Offset: 0x0014F97C
	// (set) Token: 0x06003EA2 RID: 16034 RVA: 0x001517B0 File Offset: 0x0014F9B0
	public unsafe NoteAnimation NoteAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_NoteAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_NoteAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000BFF RID: 3071
	// (get) Token: 0x06003EA3 RID: 16035 RVA: 0x001517D8 File Offset: 0x0014F9D8
	// (set) Token: 0x06003EA4 RID: 16036 RVA: 0x0015180C File Offset: 0x0014FA0C
	public unsafe GameObject notes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_notes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_notes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C00 RID: 3072
	// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x00151834 File Offset: 0x0014FA34
	// (set) Token: 0x06003EA6 RID: 16038 RVA: 0x00151868 File Offset: 0x0014FA68
	public unsafe BoxCollider MIDIEditorCollider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_MIDIEditorCollider);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<BoxCollider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_MIDIEditorCollider), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C01 RID: 3073
	// (get) Token: 0x06003EA7 RID: 16039 RVA: 0x00151890 File Offset: 0x0014FA90
	// (set) Token: 0x06003EA8 RID: 16040 RVA: 0x001518C4 File Offset: 0x0014FAC4
	public unsafe GameObject SelectionBox
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SelectionBox);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SelectionBox), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C02 RID: 3074
	// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x001518EC File Offset: 0x0014FAEC
	// (set) Token: 0x06003EAA RID: 16042 RVA: 0x00151914 File Offset: 0x0014FB14
	public unsafe bool IsAddingNote
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_IsAddingNote);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_IsAddingNote)) = value;
		}
	}

	// Token: 0x17000C03 RID: 3075
	// (get) Token: 0x06003EAB RID: 16043 RVA: 0x00151938 File Offset: 0x0014FB38
	// (set) Token: 0x06003EAC RID: 16044 RVA: 0x0015196C File Offset: 0x0014FB6C
	public unsafe List<Note> field_Private_List_1_Note_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_List_1_Note_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Note>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_List_1_Note_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C04 RID: 3076
	// (get) Token: 0x06003EAD RID: 16045 RVA: 0x00151994 File Offset: 0x0014FB94
	// (set) Token: 0x06003EAE RID: 16046 RVA: 0x001519BC File Offset: 0x0014FBBC
	public unsafe float TimeBarTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_TimeBarTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_TimeBarTime)) = value;
		}
	}

	// Token: 0x17000C05 RID: 3077
	// (get) Token: 0x06003EAF RID: 16047 RVA: 0x001519E0 File Offset: 0x0014FBE0
	// (set) Token: 0x06003EB0 RID: 16048 RVA: 0x00151A08 File Offset: 0x0014FC08
	public unsafe bool isDraggingMinimizeBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_isDraggingMinimizeBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_isDraggingMinimizeBar)) = value;
		}
	}

	// Token: 0x17000C06 RID: 3078
	// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x00151A2C File Offset: 0x0014FC2C
	// (set) Token: 0x06003EB2 RID: 16050 RVA: 0x00151A60 File Offset: 0x0014FC60
	public unsafe List<ObjectPublicSiCGKHSiFPObGISiUnique> SavedSelection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SavedSelection);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicSiCGKHSiFPObGISiUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SavedSelection), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C07 RID: 3079
	// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x00151A88 File Offset: 0x0014FC88
	// (set) Token: 0x06003EB4 RID: 16052 RVA: 0x00151AB0 File Offset: 0x0014FCB0
	public unsafe int SortAndSaveCall
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SortAndSaveCall);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SortAndSaveCall)) = value;
		}
	}

	// Token: 0x17000C08 RID: 3080
	// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x00151AD4 File Offset: 0x0014FCD4
	// (set) Token: 0x06003EB6 RID: 16054 RVA: 0x00151AFC File Offset: 0x0014FCFC
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x17000C09 RID: 3081
	// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x00151B20 File Offset: 0x0014FD20
	// (set) Token: 0x06003EB8 RID: 16056 RVA: 0x00151B48 File Offset: 0x0014FD48
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x17000C0A RID: 3082
	// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x00151B6C File Offset: 0x0014FD6C
	// (set) Token: 0x06003EBA RID: 16058 RVA: 0x00151BA0 File Offset: 0x0014FDA0
	public unsafe Object2PublicObBKEKObInKGEDInCGInUnique field_Private_Object2PublicObBKEKObInKGEDInCGInUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Object2PublicObBKEKObInKGEDInCGInUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object2PublicObBKEKObInKGEDInCGInUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Object2PublicObBKEKObInKGEDInCGInUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C0B RID: 3083
	// (get) Token: 0x06003EBB RID: 16059 RVA: 0x00151BC8 File Offset: 0x0014FDC8
	// (set) Token: 0x06003EBC RID: 16060 RVA: 0x00151BFC File Offset: 0x0014FDFC
	public unsafe Object1PublicInBBJNInEFStHHInBEDLUnique field_Private_Object1PublicInBBJNInEFStHHInBEDLUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Object1PublicInBBJNInEFStHHInBEDLUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object1PublicInBBJNInEFStHHInBEDLUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Object1PublicInBBJNInEFStHHInBEDLUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C0C RID: 3084
	// (get) Token: 0x06003EBD RID: 16061 RVA: 0x00151C24 File Offset: 0x0014FE24
	// (set) Token: 0x06003EBE RID: 16062 RVA: 0x00151C4C File Offset: 0x0014FE4C
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x17000C0D RID: 3085
	// (get) Token: 0x06003EBF RID: 16063 RVA: 0x00151C70 File Offset: 0x0014FE70
	// (set) Token: 0x06003EC0 RID: 16064 RVA: 0x00151C98 File Offset: 0x0014FE98
	public unsafe long field_Private_Int64_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int64_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int64_0)) = value;
		}
	}

	// Token: 0x17000C0E RID: 3086
	// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x00151CBC File Offset: 0x0014FEBC
	// (set) Token: 0x06003EC2 RID: 16066 RVA: 0x00151CE4 File Offset: 0x0014FEE4
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x17000C0F RID: 3087
	// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x00151D08 File Offset: 0x0014FF08
	// (set) Token: 0x06003EC4 RID: 16068 RVA: 0x00151D30 File Offset: 0x0014FF30
	public unsafe long field_Private_Int64_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int64_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Int64_1)) = value;
		}
	}

	// Token: 0x17000C10 RID: 3088
	// (get) Token: 0x06003EC5 RID: 16069 RVA: 0x00151D54 File Offset: 0x0014FF54
	// (set) Token: 0x06003EC6 RID: 16070 RVA: 0x00151D88 File Offset: 0x0014FF88
	public unsafe Il2CppStructArray<bool> TracksInSelection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_TracksInSelection);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_TracksInSelection), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C11 RID: 3089
	// (get) Token: 0x06003EC7 RID: 16071 RVA: 0x00151DB0 File Offset: 0x0014FFB0
	// (set) Token: 0x06003EC8 RID: 16072 RVA: 0x00151DD8 File Offset: 0x0014FFD8
	public unsafe int AverageVelocity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_AverageVelocity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_AverageVelocity)) = value;
		}
	}

	// Token: 0x17000C12 RID: 3090
	// (get) Token: 0x06003EC9 RID: 16073 RVA: 0x00151DFC File Offset: 0x0014FFFC
	// (set) Token: 0x06003ECA RID: 16074 RVA: 0x00151E24 File Offset: 0x00150024
	public unsafe Vector2 field_Private_Vector2_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Vector2_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
		}
	}

	// Token: 0x17000C13 RID: 3091
	// (get) Token: 0x06003ECB RID: 16075 RVA: 0x00151E48 File Offset: 0x00150048
	// (set) Token: 0x06003ECC RID: 16076 RVA: 0x00151E70 File Offset: 0x00150070
	public unsafe float SpeedForWholePiece
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SpeedForWholePiece);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_SpeedForWholePiece)) = value;
		}
	}

	// Token: 0x17000C14 RID: 3092
	// (get) Token: 0x06003ECD RID: 16077 RVA: 0x00151E94 File Offset: 0x00150094
	// (set) Token: 0x06003ECE RID: 16078 RVA: 0x00151EC8 File Offset: 0x001500C8
	public unsafe List<string> UndoFilenames
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_UndoFilenames);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_UndoFilenames), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000C15 RID: 3093
	// (get) Token: 0x06003ECF RID: 16079 RVA: 0x00151EF0 File Offset: 0x001500F0
	// (set) Token: 0x06003ED0 RID: 16080 RVA: 0x00151F18 File Offset: 0x00150118
	public unsafe int UndoCurrentIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_UndoCurrentIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOperations.NativeFieldInfoPtr_UndoCurrentIndex)) = value;
		}
	}

	// Token: 0x040032FF RID: 13055
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_NoteOperations_0;

	// Token: 0x04003300 RID: 13056
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_NoteOperations_1;

	// Token: 0x04003301 RID: 13057
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x04003302 RID: 13058
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x04003303 RID: 13059
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x04003304 RID: 13060
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x04003305 RID: 13061
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAnimation;

	// Token: 0x04003306 RID: 13062
	private static readonly IntPtr NativeFieldInfoPtr_NoteAnimation;

	// Token: 0x04003307 RID: 13063
	private static readonly IntPtr NativeFieldInfoPtr_notes;

	// Token: 0x04003308 RID: 13064
	private static readonly IntPtr NativeFieldInfoPtr_MIDIEditorCollider;

	// Token: 0x04003309 RID: 13065
	private static readonly IntPtr NativeFieldInfoPtr_SelectionBox;

	// Token: 0x0400330A RID: 13066
	private static readonly IntPtr NativeFieldInfoPtr_IsAddingNote;

	// Token: 0x0400330B RID: 13067
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Note_0;

	// Token: 0x0400330C RID: 13068
	private static readonly IntPtr NativeFieldInfoPtr_TimeBarTime;

	// Token: 0x0400330D RID: 13069
	private static readonly IntPtr NativeFieldInfoPtr_isDraggingMinimizeBar;

	// Token: 0x0400330E RID: 13070
	private static readonly IntPtr NativeFieldInfoPtr_SavedSelection;

	// Token: 0x0400330F RID: 13071
	private static readonly IntPtr NativeFieldInfoPtr_SortAndSaveCall;

	// Token: 0x04003310 RID: 13072
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x04003311 RID: 13073
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x04003312 RID: 13074
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object2PublicObBKEKObInKGEDInCGInUnique_0;

	// Token: 0x04003313 RID: 13075
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object1PublicInBBJNInEFStHHInBEDLUnique_0;

	// Token: 0x04003314 RID: 13076
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x04003315 RID: 13077
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_0;

	// Token: 0x04003316 RID: 13078
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x04003317 RID: 13079
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_1;

	// Token: 0x04003318 RID: 13080
	private static readonly IntPtr NativeFieldInfoPtr_TracksInSelection;

	// Token: 0x04003319 RID: 13081
	private static readonly IntPtr NativeFieldInfoPtr_AverageVelocity;

	// Token: 0x0400331A RID: 13082
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

	// Token: 0x0400331B RID: 13083
	private static readonly IntPtr NativeFieldInfoPtr_SpeedForWholePiece;

	// Token: 0x0400331C RID: 13084
	private static readonly IntPtr NativeFieldInfoPtr_UndoFilenames;

	// Token: 0x0400331D RID: 13085
	private static readonly IntPtr NativeFieldInfoPtr_UndoCurrentIndex;

	// Token: 0x0400331E RID: 13086
	private static readonly IntPtr NativeMethodInfoPtr_DeleteAction_Public_Void_1;

	// Token: 0x0400331F RID: 13087
	private static readonly IntPtr NativeMethodInfoPtr_OnMouseDown_Private_Void_0;

	// Token: 0x04003320 RID: 13088
	private static readonly IntPtr NativeMethodInfoPtr_UndoAction_Public_Void_1;

	// Token: 0x04003321 RID: 13089
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04003322 RID: 13090
	private static readonly IntPtr NativeMethodInfoPtr_ResetUndoState_Public_Void_1;

	// Token: 0x04003323 RID: 13091
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04003324 RID: 13092
	private static readonly IntPtr NativeMethodInfoPtr_OperateOnSelectedNotes_Public_Void_EnumNPublicSealedvaMoDrDeDrAsCh7vUnique_Single_Int32_Int32_Int32_0;

	// Token: 0x04003325 RID: 13093
	private static readonly IntPtr NativeMethodInfoPtr_StartNoteSelectionDrag_Public_Void_1;

	// Token: 0x04003326 RID: 13094
	private static readonly IntPtr NativeMethodInfoPtr_GetUndoFilename_Public_String_0;

	// Token: 0x04003327 RID: 13095
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_0;

	// Token: 0x04003328 RID: 13096
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04003329 RID: 13097
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x0400332A RID: 13098
	private static readonly IntPtr NativeMethodInfoPtr_RestoreUndoState_Public_Void_1;

	// Token: 0x0400332B RID: 13099
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_1;

	// Token: 0x0400332C RID: 13100
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_set_Void_NoteOperations_PDM_0;

	// Token: 0x0400332D RID: 13101
	private static readonly IntPtr NativeMethodInfoPtr_UpdateNoteEvents_Public_Void_Int32_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_Int32_0;

	// Token: 0x0400332E RID: 13102
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x0400332F RID: 13103
	private static readonly IntPtr NativeMethodInfoPtr_UpdateTrackButtons_Public_Void_1;

	// Token: 0x04003330 RID: 13104
	private static readonly IntPtr NativeMethodInfoPtr_InSavedSelection_Public_Boolean_Object2PublicObBKEKObInKGEDInCGInUnique_0;

	// Token: 0x04003331 RID: 13105
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04003332 RID: 13106
	private static readonly IntPtr NativeMethodInfoPtr_PianoRollToEventTime_Public_Single_1;

	// Token: 0x04003333 RID: 13107
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04003334 RID: 13108
	private static readonly IntPtr NativeMethodInfoPtr_UpdateTracksInSelection_Public_Void_List_1_Note_0;

	// Token: 0x04003335 RID: 13109
	private static readonly IntPtr NativeMethodInfoPtr_RedoAction_Public_Void_1;

	// Token: 0x04003336 RID: 13110
	private static readonly IntPtr NativeMethodInfoPtr_UpdateAverageVelocity_Public_Void_List_1_Note_0;

	// Token: 0x04003337 RID: 13111
	private static readonly IntPtr NativeMethodInfoPtr_AddNoteDrag_Public_Void_1;

	// Token: 0x04003338 RID: 13112
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04003339 RID: 13113
	private static readonly IntPtr NativeMethodInfoPtr_GetUndoFilePath_Public_String_0;

	// Token: 0x0400333A RID: 13114
	private static readonly IntPtr NativeMethodInfoPtr_CalculatePhysicalSpeedForWholePiece_Public_Void_1;

	// Token: 0x0400333B RID: 13115
	private static readonly IntPtr NativeMethodInfoPtr_SelectionUpdated_Public_Void_1;

	// Token: 0x0400333C RID: 13116
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_0;

	// Token: 0x0400333D RID: 13117
	private static readonly IntPtr NativeMethodInfoPtr_SetEditorZoom_Public_Void_1;

	// Token: 0x0400333E RID: 13118
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x0400333F RID: 13119
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04003340 RID: 13120
	private static readonly IntPtr NativeMethodInfoPtr_PosToPitch_Public_Int32_0;

	// Token: 0x04003341 RID: 13121
	private static readonly IntPtr NativeMethodInfoPtr_SetNoteEventTime_Public_Void_Int32_Int32_Single_Single_0;

	// Token: 0x04003342 RID: 13122
	private static readonly IntPtr NativeMethodInfoPtr_UpdateEvents_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_MidiSequencer_Int32_0;

	// Token: 0x04003343 RID: 13123
	private static readonly IntPtr NativeMethodInfoPtr_SaveSelection_Public_Void_1;

	// Token: 0x04003344 RID: 13124
	private static readonly IntPtr NativeMethodInfoPtr_AddNote_Public_Void_Int32_Single_Single_Int32_Int32_Int32_Boolean_0;

	// Token: 0x04003345 RID: 13125
	private static readonly IntPtr NativeMethodInfoPtr_PrintNote_Public_Void_Note_String_0;

	// Token: 0x04003346 RID: 13126
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_0;

	// Token: 0x04003347 RID: 13127
	private static readonly IntPtr NativeMethodInfoPtr_SplitAction_Public_Void_1;

	// Token: 0x04003348 RID: 13128
	private static readonly IntPtr NativeMethodInfoPtr_GetSelectedNotes_Public_List_1_Note_0;

	// Token: 0x04003349 RID: 13129
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x0400334A RID: 13130
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x0400334B RID: 13131
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x0400334C RID: 13132
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_NoteOperations_0;

	// Token: 0x0400334D RID: 13133
	private static readonly IntPtr NativeMethodInfoPtr_SortAndSaveMIDI_Public_Void_1;

	// Token: 0x0400334E RID: 13134
	private static readonly IntPtr NativeMethodInfoPtr_AlignBeginningAction_Public_Void_1;

	// Token: 0x0400334F RID: 13135
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

	// Token: 0x04003350 RID: 13136
	private static readonly IntPtr NativeMethodInfoPtr_OnMouseUp_Private_Void_0;

	// Token: 0x04003351 RID: 13137
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

	// Token: 0x04003352 RID: 13138
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_Single_PDM_0;

	// Token: 0x04003353 RID: 13139
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Object2PublicObBKEKObInKGEDInCGInUnique_Single_Single_MidiSequencer_Int32_PDM_0;

	// Token: 0x04003354 RID: 13140
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_List_1_Note_PDM_0;

	// Token: 0x04003355 RID: 13141
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

	// Token: 0x04003356 RID: 13142
	private static readonly IntPtr NativeMethodInfoPtr_JoinAction_Public_Void_1;

	// Token: 0x04003357 RID: 13143
	private static readonly IntPtr NativeMethodInfoPtr_CreateMIDIUndoState_Public_Void_1;

	// Token: 0x04003358 RID: 13144
	private static readonly IntPtr NativeMethodInfoPtr_CutAction_Public_Void_1;

	// Token: 0x04003359 RID: 13145
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x0400335A RID: 13146
	private static readonly IntPtr NativeMethodInfoPtr_AddMouseNote_Public_Void_1;

	// Token: 0x0400335B RID: 13147
	private static readonly IntPtr NativeMethodInfoPtr_RestoreSavedSelection_Public_Void_1;

	// Token: 0x0400335C RID: 13148
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

	// Token: 0x0400335D RID: 13149
	private static readonly IntPtr NativeMethodInfoPtr_NoteSelectionDragAction_Public_Void_1;

	// Token: 0x0400335E RID: 13150
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

	// Token: 0x0400335F RID: 13151
	private static readonly IntPtr NativeMethodInfoPtr_PosToTime_Public_Single_1;

	// Token: 0x04003360 RID: 13152
	private static readonly IntPtr NativeMethodInfoPtr_NoteDragEdgeOperation_Public_Void_String_Single_0;

	// Token: 0x04003361 RID: 13153
	private static readonly IntPtr NativeMethodInfoPtr_OnMouseDrag_Private_Void_0;

	// Token: 0x04003362 RID: 13154
	private static readonly IntPtr NativeMethodInfoPtr_OnMouseUpAsButton_Private_Void_0;

	// Token: 0x04003363 RID: 13155
	private static readonly IntPtr NativeMethodInfoPtr_AlignEndAction_Public_Void_1;

	// Token: 0x04003364 RID: 13156
	private static readonly IntPtr NativeMethodInfoPtr_CopyAction_Public_Void_1;

	// Token: 0x04003365 RID: 13157
	private static readonly IntPtr NativeMethodInfoPtr_PasteAction_Public_Void_1;

	// Token: 0x04003366 RID: 13158
	private static readonly IntPtr NativeMethodInfoPtr_DeleteNoteEvents_Public_Void_List_1_Note_0;

	// Token: 0x04003367 RID: 13159
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_NoteOperations_PDM_0;

	// Token: 0x02000147 RID: 327
	[ObfuscatedName("NoteOperations/APBLHAMNFGO")]
	public enum EnumNPublicSealedvaMoDrDeDrAsCh7vUnique
	{
		// Token: 0x04003369 RID: 13161
		Move,
		// Token: 0x0400336A RID: 13162
		DragStart,
		// Token: 0x0400336B RID: 13163
		DragEnd,
		// Token: 0x0400336C RID: 13164
		Delete,
		// Token: 0x0400336D RID: 13165
		AssignTrack,
		// Token: 0x0400336E RID: 13166
		ChangeVelocity
	}
}
