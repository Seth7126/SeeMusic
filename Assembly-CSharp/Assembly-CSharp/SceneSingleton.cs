using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Threading.Tasks;
using ImaginationOverflow.UniversalFileAssociation.Data;
using Parse;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Token: 0x020000E5 RID: 229
public class SceneSingleton : MonoBehaviour
{
	// Token: 0x06002688 RID: 9864 RVA: 0x000D7EF8 File Offset: 0x000D60F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105809, XrefRangeEnd = 105845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_ParseObject_PDM_0(Task<ParseObject> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06002689 RID: 9865 RVA: 0x000D7F54 File Offset: 0x000D6154
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 105857, RefRangeEnd = 105873, XrefRangeStart = 105845, XrefRangeEnd = 105857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateWatermark()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_UpdateWatermark_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600268A RID: 9866 RVA: 0x000D7F98 File Offset: 0x000D6198
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105873, XrefRangeEnd = 105917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicSiGLStFGICStPISiCoENUnique Method_Public_ObjectPublicSiGLStFGICStPISiCoENUnique_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Public_ObjectPublicSiGLStFGICStPISiCoENUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicSiGLStFGICStPISiCoENUnique>(intPtr3) : null;
	}

	// Token: 0x0600268B RID: 9867 RVA: 0x000D7FF0 File Offset: 0x000D61F0
	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 106067, RefRangeEnd = 106077, XrefRangeStart = 105917, XrefRangeEnd = 106067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ParseCurrentPiece()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_ParseCurrentPiece_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600268C RID: 9868 RVA: 0x000D8034 File Offset: 0x000D6234
	[CallerCount(98)]
	[CachedScanResults(RefRangeStart = 106100, RefRangeEnd = 106198, XrefRangeStart = 106077, XrefRangeEnd = 106100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddUndoState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_AddUndoState_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600268D RID: 9869 RVA: 0x000D8078 File Offset: 0x000D6278
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106198, XrefRangeEnd = 106209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600268E RID: 9870 RVA: 0x000D80BC File Offset: 0x000D62BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106209, XrefRangeEnd = 106226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_EnumNPublicSealedvaOfPeErMiNe6vUnique_PDM_0(InternetReachabilityVerifier.EnumNPublicSealedvaOfPeErMiNe6vUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_EnumNPublicSealedvaOfPeErMiNe6vUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600268F RID: 9871 RVA: 0x000D8110 File Offset: 0x000D6310
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106226, XrefRangeEnd = 106231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06002690 RID: 9872 RVA: 0x000D8168 File Offset: 0x000D6368
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106231, XrefRangeEnd = 106235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_ScreenSizeChangeEvent(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_remove_ScreenSizeChangeEvent_Public_rem_Void_MulticastDelegateNPublicSealedVoInInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06002691 RID: 9873 RVA: 0x000D81C4 File Offset: 0x000D63C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106235, XrefRangeEnd = 106293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Private_Boolean_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x000D8214 File Offset: 0x000D6414
	[CallerCount(35)]
	[CachedScanResults(RefRangeStart = 106320, RefRangeEnd = 106355, XrefRangeStart = 106293, XrefRangeEnd = 106320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateUndoState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_UpdateUndoState_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002693 RID: 9875 RVA: 0x000D8258 File Offset: 0x000D6458
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 106372, RefRangeEnd = 106378, XrefRangeStart = 106355, XrefRangeEnd = 106372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetFramerate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SetFramerate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x170008AF RID: 2223
	// (get) Token: 0x060026CC RID: 9932 RVA: 0x000D946C File Offset: 0x000D766C
	// (set) Token: 0x06002694 RID: 9876 RVA: 0x000D829C File Offset: 0x000D649C
	public unsafe static SceneSingleton prop_SceneSingleton_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109291, XrefRangeEnd = 109293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_get_Instance_Public_Static_get_SceneSingleton_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106378, XrefRangeEnd = 106382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Static_set_Void_SceneSingleton_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06002695 RID: 9877 RVA: 0x000D82E8 File Offset: 0x000D64E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106382, XrefRangeEnd = 106450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002696 RID: 9878 RVA: 0x000D832C File Offset: 0x000D652C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106450, XrefRangeEnd = 106459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002697 RID: 9879 RVA: 0x000D8370 File Offset: 0x000D6570
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106459, XrefRangeEnd = 106461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002698 RID: 9880 RVA: 0x000D83B4 File Offset: 0x000D65B4
	[CallerCount(0)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_Int32_Int32_0(int param_1, int param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneSingleton.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002699 RID: 9881 RVA: 0x000D8428 File Offset: 0x000D6628
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 106467, RefRangeEnd = 106472, XrefRangeStart = 106461, XrefRangeEnd = 106467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FirstRunSetAVProVideo()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_FirstRunSetAVProVideo_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600269A RID: 9882 RVA: 0x000D846C File Offset: 0x000D666C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106472, XrefRangeEnd = 106479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Il2CppStructArray<Color>> FloatStagToColorArray(Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<float>>> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_FloatStagToColorArray_Public_Il2CppReferenceArray_1_Il2CppStructArray_1_Color_Il2CppReferenceArray_1_Il2CppReferenceArray_1_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Color>>>(intPtr3) : null;
		}
	}

	// Token: 0x0600269B RID: 9883 RVA: 0x000D84DC File Offset: 0x000D66DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106479, XrefRangeEnd = 106515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_ParseObject_PDM_1(Task<ParseObject> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600269C RID: 9884 RVA: 0x000D8538 File Offset: 0x000D6738
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106559, RefRangeEnd = 106561, XrefRangeStart = 106515, XrefRangeEnd = 106559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicSiGLStFGICStPISiCoENUnique CreateColorSave()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_CreateColorSave_Public_ObjectPublicSiGLStFGICStPISiCoENUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicSiGLStFGICStPISiCoENUnique>(intPtr3) : null;
	}

	// Token: 0x0600269D RID: 9885 RVA: 0x000D8590 File Offset: 0x000D6790
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 106898, RefRangeEnd = 106904, XrefRangeStart = 106561, XrefRangeEnd = 106898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadPreferences(bool param_1 = false, bool param_2 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_LoadPreferences_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600269E RID: 9886 RVA: 0x000D85F8 File Offset: 0x000D67F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106904, XrefRangeEnd = 106909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600269F RID: 9887 RVA: 0x000D8650 File Offset: 0x000D6850
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106909, XrefRangeEnd = 106948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitializeInternetReachabilityVerifier()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_InitializeInternetReachabilityVerifier_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A0 RID: 9888 RVA: 0x000D8694 File Offset: 0x000D6894
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A1 RID: 9889 RVA: 0x000D86D8 File Offset: 0x000D68D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106948, XrefRangeEnd = 107305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SceneSingleton()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A2 RID: 9890 RVA: 0x000D8724 File Offset: 0x000D6924
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107305, XrefRangeEnd = 107317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A3 RID: 9891 RVA: 0x000D8768 File Offset: 0x000D6968
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 107344, RefRangeEnd = 107365, XrefRangeStart = 107317, XrefRangeEnd = 107344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangeSaveFileTo(int param_1, int param_2 = -1)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_ChangeSaveFileTo_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A4 RID: 9892 RVA: 0x000D87D0 File Offset: 0x000D69D0
	[CallerCount(30)]
	[CachedScanResults(RefRangeStart = 107382, RefRangeEnd = 107412, XrefRangeStart = 107365, XrefRangeEnd = 107382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RedoButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_RedoButtonAction_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A5 RID: 9893 RVA: 0x000D8814 File Offset: 0x000D6A14
	[CallerCount(84)]
	[CachedScanResults(RefRangeStart = 107538, RefRangeEnd = 107622, XrefRangeStart = 107412, XrefRangeEnd = 107538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAspect(bool param_1 = false, bool param_2 = false, bool param_3 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SetAspect_Public_Void_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A6 RID: 9894 RVA: 0x000D8890 File Offset: 0x000D6A90
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 107633, RefRangeEnd = 107649, XrefRangeStart = 107622, XrefRangeEnd = 107633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPhysicalAnimationSpeed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SetPhysicalAnimationSpeed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A7 RID: 9895 RVA: 0x000D88D4 File Offset: 0x000D6AD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107649, XrefRangeEnd = 107659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CustomReachabilityDelegate(UnityWebRequest param_1, string param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_CustomReachabilityDelegate_Public_Boolean_UnityWebRequest_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060026A8 RID: 9896 RVA: 0x000D8954 File Offset: 0x000D6B54
	[CallerCount(193)]
	[CachedScanResults(RefRangeStart = 107660, RefRangeEnd = 107853, XrefRangeStart = 107659, XrefRangeEnd = 107660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SavePiecesXML(bool param_1 = true, bool param_2 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SavePiecesXML_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026A9 RID: 9897 RVA: 0x000D89BC File Offset: 0x000D6BBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107853, XrefRangeEnd = 107857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026AA RID: 9898 RVA: 0x000D8A00 File Offset: 0x000D6C00
	[CallerCount(39)]
	[CachedScanResults(RefRangeStart = 107861, RefRangeEnd = 107900, XrefRangeStart = 107857, XrefRangeEnd = 107861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetMinimized()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_GetMinimized_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060026AB RID: 9899 RVA: 0x000D8A50 File Offset: 0x000D6C50
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107900, XrefRangeEnd = 107936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026AC RID: 9900 RVA: 0x000D8A94 File Offset: 0x000D6C94
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107936, XrefRangeEnd = 107966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CopySampleFiles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_CopySampleFiles_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026AD RID: 9901 RVA: 0x000D8AD8 File Offset: 0x000D6CD8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107966, XrefRangeEnd = 108035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeleteOldRenderFiles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_DeleteOldRenderFiles_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026AE RID: 9902 RVA: 0x000D8B1C File Offset: 0x000D6D1C
	[CallerCount(27)]
	[CachedScanResults(RefRangeStart = 108036, RefRangeEnd = 108063, XrefRangeStart = 108035, XrefRangeEnd = 108036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SliderEndDragAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SliderEndDragAction_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x000D8B60 File Offset: 0x000D6D60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108063, XrefRangeEnd = 108089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026B0 RID: 9904 RVA: 0x000D8BA4 File Offset: 0x000D6DA4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 108094, RefRangeEnd = 108095, XrefRangeStart = 108089, XrefRangeEnd = 108094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Color> FloatToColorArray(Il2CppReferenceArray<Il2CppStructArray<float>> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_FloatToColorArray_Public_Il2CppStructArray_1_Color_Il2CppReferenceArray_1_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr3) : null;
		}
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x000D8C14 File Offset: 0x000D6E14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108095, XrefRangeEnd = 108108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Int32_Int32_PDM_0(int param_1, int param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026B2 RID: 9906 RVA: 0x000D8C7C File Offset: 0x000D6E7C
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 108193, RefRangeEnd = 108200, XrefRangeStart = 108108, XrefRangeEnd = 108193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckForReview()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_CheckForReview_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026B3 RID: 9907 RVA: 0x000D8CC0 File Offset: 0x000D6EC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108200, XrefRangeEnd = 108206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026B4 RID: 9908 RVA: 0x000D8D04 File Offset: 0x000D6F04
	[CallerCount(0)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_Int32_Int32_1(int param_1, int param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneSingleton.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026B5 RID: 9909 RVA: 0x000D8D78 File Offset: 0x000D6F78
	[CallerCount(158)]
	[CachedScanResults(RefRangeStart = 108206, RefRangeEnd = 108364, XrefRangeStart = 108206, XrefRangeEnd = 108206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetUseAVProVideo()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_GetUseAVProVideo_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060026B6 RID: 9910 RVA: 0x000D8DC8 File Offset: 0x000D6FC8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108364, XrefRangeEnd = 108426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_ParseObject_PDM_2(Task<ParseObject> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060026B7 RID: 9911 RVA: 0x000D8E24 File Offset: 0x000D7024
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108426, XrefRangeEnd = 108586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CopySampleSave()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_CopySampleSave_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026B8 RID: 9912 RVA: 0x000D8E68 File Offset: 0x000D7068
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 108591, RefRangeEnd = 108592, XrefRangeStart = 108586, XrefRangeEnd = 108591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator GetWK()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_GetWK_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060026B9 RID: 9913 RVA: 0x000D8EC0 File Offset: 0x000D70C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108592, XrefRangeEnd = 108604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026BA RID: 9914 RVA: 0x000D8F04 File Offset: 0x000D7104
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 108631, RefRangeEnd = 108633, XrefRangeStart = 108604, XrefRangeEnd = 108631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadUndoState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_LoadUndoState_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026BB RID: 9915 RVA: 0x000D8F48 File Offset: 0x000D7148
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108633, XrefRangeEnd = 108638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Start_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060026BC RID: 9916 RVA: 0x000D8FA0 File Offset: 0x000D71A0
	[CallerCount(0)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_Int32_Int32_2(int param_1, int param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneSingleton.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026BD RID: 9917 RVA: 0x000D9014 File Offset: 0x000D7214
	[CallerCount(30)]
	[CachedScanResults(RefRangeStart = 108703, RefRangeEnd = 108733, XrefRangeStart = 108638, XrefRangeEnd = 108703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadPiecesInSaveFile(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_LoadPiecesInSaveFile_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060026BE RID: 9918 RVA: 0x000D9068 File Offset: 0x000D7268
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108733, XrefRangeEnd = 108739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x000D90AC File Offset: 0x000D72AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108739, XrefRangeEnd = 108803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadSampleSaveFiles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_LoadSampleSaveFiles_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026C0 RID: 9920 RVA: 0x000D90F0 File Offset: 0x000D72F0
	[CallerCount(30)]
	[CachedScanResults(RefRangeStart = 108957, RefRangeEnd = 108987, XrefRangeStart = 108803, XrefRangeEnd = 108957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBloom(float param_1 = 0.45f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SetBloom_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060026C1 RID: 9921 RVA: 0x000D9144 File Offset: 0x000D7344
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060026C2 RID: 9922 RVA: 0x000D9194 File Offset: 0x000D7394
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 108987, XrefRangeEnd = 109111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026C3 RID: 9923 RVA: 0x000D91D8 File Offset: 0x000D73D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109111, XrefRangeEnd = 109130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026C4 RID: 9924 RVA: 0x000D921C File Offset: 0x000D741C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109130, XrefRangeEnd = 109134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_ScreenSizeChangeEvent(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_add_ScreenSizeChangeEvent_Public_add_Void_MulticastDelegateNPublicSealedVoInInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060026C5 RID: 9925 RVA: 0x000D9278 File Offset: 0x000D7478
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109134, XrefRangeEnd = 109143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026C6 RID: 9926 RVA: 0x000D92BC File Offset: 0x000D74BC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 109145, RefRangeEnd = 109146, XrefRangeStart = 109143, XrefRangeEnd = 109145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetQualityLevel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SetQualityLevel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026C7 RID: 9927 RVA: 0x000D9300 File Offset: 0x000D7500
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109146, XrefRangeEnd = 109172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GetNetTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_GetNetTime_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026C8 RID: 9928 RVA: 0x000D9344 File Offset: 0x000D7544
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 109189, RefRangeEnd = 109194, XrefRangeStart = 109172, XrefRangeEnd = 109189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SwitchResolution()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SwitchResolution_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x000D9388 File Offset: 0x000D7588
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109194, XrefRangeEnd = 109218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x000D93CC File Offset: 0x000D75CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109218, XrefRangeEnd = 109283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_ParseObject_PDM_3(Task<ParseObject> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x000D9428 File Offset: 0x000D7628
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 109290, RefRangeEnd = 109291, XrefRangeStart = 109283, XrefRangeEnd = 109290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWatermarkPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SetWatermarkPosition_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026CD RID: 9933 RVA: 0x000D94B4 File Offset: 0x000D76B4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 109298, RefRangeEnd = 109299, XrefRangeStart = 109293, XrefRangeEnd = 109298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator GetK()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_GetK_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060026CE RID: 9934 RVA: 0x000D950C File Offset: 0x000D770C
	[CallerCount(52)]
	[CachedScanResults(RefRangeStart = 109304, RefRangeEnd = 109356, XrefRangeStart = 109299, XrefRangeEnd = 109304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator ChangePieceTo(int param_1, bool param_2 = false, bool param_3 = false)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_ChangePieceTo_Public_IEnumerator_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060026CF RID: 9935 RVA: 0x000D959C File Offset: 0x000D779C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 109507, RefRangeEnd = 109512, XrefRangeStart = 109356, XrefRangeEnd = 109507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026D0 RID: 9936 RVA: 0x000D95E0 File Offset: 0x000D77E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109512, XrefRangeEnd = 109531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandlePlatformSpecificPrefs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_HandlePlatformSpecificPrefs_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026D1 RID: 9937 RVA: 0x000D9624 File Offset: 0x000D7824
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060026D2 RID: 9938 RVA: 0x000D9674 File Offset: 0x000D7874
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 109539, RefRangeEnd = 109544, XrefRangeStart = 109531, XrefRangeEnd = 109539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060026D3 RID: 9939 RVA: 0x000D96D0 File Offset: 0x000D78D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109544, XrefRangeEnd = 109569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026D4 RID: 9940 RVA: 0x000D9714 File Offset: 0x000D7914
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 109574, RefRangeEnd = 109575, XrefRangeStart = 109569, XrefRangeEnd = 109574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator UpdateVersionList()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_UpdateVersionList_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060026D5 RID: 9941 RVA: 0x000D976C File Offset: 0x000D796C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109575, XrefRangeEnd = 109611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_FileInformation_PDM_0(FileInformation param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_FileInformation_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060026D6 RID: 9942 RVA: 0x000D97C8 File Offset: 0x000D79C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109611, XrefRangeEnd = 109618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026D7 RID: 9943 RVA: 0x000D980C File Offset: 0x000D7A0C
	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 109714, RefRangeEnd = 109727, XrefRangeStart = 109618, XrefRangeEnd = 109714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangeColorSave()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_ChangeColorSave_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026D8 RID: 9944 RVA: 0x000D9850 File Offset: 0x000D7A50
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109727, XrefRangeEnd = 109739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026D9 RID: 9945 RVA: 0x000D9894 File Offset: 0x000D7A94
	[CallerCount(31)]
	[CachedScanResults(RefRangeStart = 109753, RefRangeEnd = 109784, XrefRangeStart = 109739, XrefRangeEnd = 109753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UndoButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_UndoButtonAction_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026DA RID: 9946 RVA: 0x000D98D8 File Offset: 0x000D7AD8
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 109834, RefRangeEnd = 109845, XrefRangeStart = 109784, XrefRangeEnd = 109834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoadSaveFiles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_LoadSaveFiles_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026DB RID: 9947 RVA: 0x000D991C File Offset: 0x000D7B1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 109845, XrefRangeEnd = 109867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026DC RID: 9948 RVA: 0x000D9960 File Offset: 0x000D7B60
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 109918, RefRangeEnd = 109925, XrefRangeStart = 109867, XrefRangeEnd = 109918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVideoResolution()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.NativeMethodInfoPtr_SetVideoResolution_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060026DD RID: 9949 RVA: 0x000D99A4 File Offset: 0x000D7BA4
	// Note: this type is marked as 'beforefieldinit'.
	static SceneSingleton()
	{
		Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SceneSingleton");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr);
		SceneSingleton.NativeFieldInfoPtr_field_Private_Static_SceneSingleton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "JOHCOGCAEAK");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Static_SceneSingleton_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "<HOLNFGBMPDC>k__BackingField");
		SceneSingleton.NativeFieldInfoPtr_Account = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Account");
		SceneSingleton.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIControl");
		SceneSingleton.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UIManager");
		SceneSingleton.NativeFieldInfoPtr_NoteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteAnimation");
		SceneSingleton.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardAnimation");
		SceneSingleton.NativeFieldInfoPtr_ParticleAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleAnimation");
		SceneSingleton.NativeFieldInfoPtr_NoteOperations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteOperations");
		SceneSingleton.NativeFieldInfoPtr_Preferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Preferences");
		SceneSingleton.NativeFieldInfoPtr_versionNotes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "versionNotes");
		SceneSingleton.NativeFieldInfoPtr_appVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "appVersion");
		SceneSingleton.NativeFieldInfoPtr_mostRecentVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "mostRecentVersion");
		SceneSingleton.NativeFieldInfoPtr_updateAvailable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "updateAvailable");
		SceneSingleton.NativeFieldInfoPtr_TooltipsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TooltipsOn");
		SceneSingleton.NativeFieldInfoPtr_RenderedVideos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderedVideos");
		SceneSingleton.NativeFieldInfoPtr_hasAskedForReview = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "hasAskedForReview");
		SceneSingleton.NativeFieldInfoPtr_AppRater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AppRater");
		SceneSingleton.NativeFieldInfoPtr_VFXEmittersOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VFXEmittersOn");
		SceneSingleton.NativeFieldInfoPtr_PerlinTurbulenceOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PerlinTurbulenceOn");
		SceneSingleton.NativeFieldInfoPtr_VFXSaberOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VFXSaberOn");
		SceneSingleton.NativeFieldInfoPtr_AnimationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AnimationSpeed");
		SceneSingleton.NativeFieldInfoPtr_animationSpeedFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "animationSpeedFactor");
		SceneSingleton.NativeFieldInfoPtr_physicalAnimationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "physicalAnimationSpeed");
		SceneSingleton.NativeFieldInfoPtr_EditorZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "EditorZoom");
		SceneSingleton.NativeFieldInfoPtr_purchaser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "purchaser");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NEGJKBHMFCN");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ONAMMMBKHEE");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AMHGKJKHIGI");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "DIFIPMFNKBM");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "FCEEDFLIJHK");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "IGEKCAOHKHG");
		SceneSingleton.NativeFieldInfoPtr_sceneWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "sceneWidth");
		SceneSingleton.NativeFieldInfoPtr_sceneHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "sceneHeight");
		SceneSingleton.NativeFieldInfoPtr_VisualizationAspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VisualizationAspectRatio");
		SceneSingleton.NativeFieldInfoPtr_animationWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "animationWidth");
		SceneSingleton.NativeFieldInfoPtr_animationHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "animationHeight");
		SceneSingleton.NativeFieldInfoPtr_animationAspect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "animationAspect");
		SceneSingleton.NativeFieldInfoPtr_RenderEndPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderEndPadding");
		SceneSingleton.NativeFieldInfoPtr_pianoRollDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "pianoRollDelay");
		SceneSingleton.NativeFieldInfoPtr_PianoRollDistanceBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PianoRollDistanceBuffer");
		SceneSingleton.NativeFieldInfoPtr_PianoRollBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PianoRollBuffer");
		SceneSingleton.NativeFieldInfoPtr_MIDIStartTimeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIStartTimeBuffer");
		SceneSingleton.NativeFieldInfoPtr_keyboardWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "keyboardWidth");
		SceneSingleton.NativeFieldInfoPtr_keyboardHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "keyboardHeight");
		SceneSingleton.NativeFieldInfoPtr_KeyboardPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardPosition");
		SceneSingleton.NativeFieldInfoPtr_KeyboardHorizontalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardHorizontalOffset");
		SceneSingleton.NativeFieldInfoPtr_KeyboardScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardScale");
		SceneSingleton.NativeFieldInfoPtr_KeyboardOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardOpacity");
		SceneSingleton.NativeFieldInfoPtr_KeyboardBaseOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardBaseOpacity");
		SceneSingleton.NativeFieldInfoPtr_KeyboardBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardBrightness");
		SceneSingleton.NativeFieldInfoPtr_BloomAffectsKeyboard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BloomAffectsKeyboard");
		SceneSingleton.NativeFieldInfoPtr_ParticleOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleOpacity");
		SceneSingleton.NativeFieldInfoPtr_ParticleLifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleLifetime");
		SceneSingleton.NativeFieldInfoPtr_ParticleBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleBrightness");
		SceneSingleton.NativeFieldInfoPtr_ParticleCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleCount");
		SceneSingleton.NativeFieldInfoPtr_ParticleSmokeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleSmokeCount");
		SceneSingleton.NativeFieldInfoPtr_ParticleStreakletCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleStreakletCount");
		SceneSingleton.NativeFieldInfoPtr_ParticleSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleSize");
		SceneSingleton.NativeFieldInfoPtr_ParticleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleSpeed");
		SceneSingleton.NativeFieldInfoPtr_ParticleTurbulence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleTurbulence");
		SceneSingleton.NativeFieldInfoPtr_TurbulenceX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TurbulenceX");
		SceneSingleton.NativeFieldInfoPtr_TurbulenceY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TurbulenceY");
		SceneSingleton.NativeFieldInfoPtr_TurbulenceZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TurbulenceZ");
		SceneSingleton.NativeFieldInfoPtr_TurbulenceOctaves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TurbulenceOctaves");
		SceneSingleton.NativeFieldInfoPtr_OctaveScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "OctaveScale");
		SceneSingleton.NativeFieldInfoPtr_OctaveMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "OctaveMultiplier");
		SceneSingleton.NativeFieldInfoPtr_StreakletTurbulence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "StreakletTurbulence");
		SceneSingleton.NativeFieldInfoPtr_TurbulenceFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TurbulenceFrequency");
		SceneSingleton.NativeFieldInfoPtr_EvolutionSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "EvolutionSpeed");
		SceneSingleton.NativeFieldInfoPtr_ParticleSpread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleSpread");
		SceneSingleton.NativeFieldInfoPtr_EmitterWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "EmitterWidth");
		SceneSingleton.NativeFieldInfoPtr_ParticleTwirl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleTwirl");
		SceneSingleton.NativeFieldInfoPtr_TwirlVariance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TwirlVariance");
		SceneSingleton.NativeFieldInfoPtr_TurbulenceMovesWith = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TurbulenceMovesWith");
		SceneSingleton.NativeFieldInfoPtr_MotionTrailOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MotionTrailOn");
		SceneSingleton.NativeFieldInfoPtr_LaunchSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LaunchSpeed");
		SceneSingleton.NativeFieldInfoPtr_RandomizeDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RandomizeDirection");
		SceneSingleton.NativeFieldInfoPtr_RandomizeSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RandomizeSpeed");
		SceneSingleton.NativeFieldInfoPtr_AirFriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AirFriction");
		SceneSingleton.NativeFieldInfoPtr_GravityCurl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GravityCurl");
		SceneSingleton.NativeFieldInfoPtr_ParticleRaysOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleRaysOn");
		SceneSingleton.NativeFieldInfoPtr_ParticleRayLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleRayLength");
		SceneSingleton.NativeFieldInfoPtr_ParticleRayOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleRayOpacity");
		SceneSingleton.NativeFieldInfoPtr_ParticleRayAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleRayAngle");
		SceneSingleton.NativeFieldInfoPtr_ParticleRaySpread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleRaySpread");
		SceneSingleton.NativeFieldInfoPtr_ParticleAlphaFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleAlphaFactor");
		SceneSingleton.NativeFieldInfoPtr_ParticleAdditiveFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleAdditiveFactor");
		SceneSingleton.NativeFieldInfoPtr_FireOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "FireOpacity");
		SceneSingleton.NativeFieldInfoPtr_FireScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "FireScale");
		SceneSingleton.NativeFieldInfoPtr_SmokeOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SmokeOpacity");
		SceneSingleton.NativeFieldInfoPtr_StreakletLifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "StreakletLifetime");
		SceneSingleton.NativeFieldInfoPtr_StreakletWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "StreakletWidth");
		SceneSingleton.NativeFieldInfoPtr_StreakletOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "StreakletOpacity");
		SceneSingleton.NativeFieldInfoPtr_StreakletSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "StreakletSpeed");
		SceneSingleton.NativeFieldInfoPtr_SaberType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberType");
		SceneSingleton.NativeFieldInfoPtr_SaberBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberBrightness");
		SceneSingleton.NativeFieldInfoPtr_SaberBrightnessColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberBrightnessColor");
		SceneSingleton.NativeFieldInfoPtr_SaberOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberOpacity");
		SceneSingleton.NativeFieldInfoPtr_SaberSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberSpeed");
		SceneSingleton.NativeFieldInfoPtr_SaberThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberThreshold");
		SceneSingleton.NativeFieldInfoPtr_SaberSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberSoftness");
		SceneSingleton.NativeFieldInfoPtr_SaberBlendFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberBlendFactor");
		SceneSingleton.NativeFieldInfoPtr_SaberCoreWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberCoreWidth");
		SceneSingleton.NativeFieldInfoPtr_SaberCoreOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberCoreOpacity");
		SceneSingleton.NativeFieldInfoPtr_SaberWindSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberWindSpeed");
		SceneSingleton.NativeFieldInfoPtr_SaberEvolutionSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberEvolutionSpeed");
		SceneSingleton.NativeFieldInfoPtr_SaberDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberDistortion");
		SceneSingleton.NativeFieldInfoPtr_SaberDistortionFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberDistortionFrequency");
		SceneSingleton.NativeFieldInfoPtr_SaberStaticDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberStaticDistortion");
		SceneSingleton.NativeFieldInfoPtr_SaberStaticFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberStaticFrequency");
		SceneSingleton.NativeFieldInfoPtr_SaberStaticHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberStaticHeight");
		SceneSingleton.NativeFieldInfoPtr_SaberStaticOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberStaticOpacity");
		SceneSingleton.NativeFieldInfoPtr_MIDIFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIFile");
		SceneSingleton.NativeFieldInfoPtr_AudioFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AudioFile");
		SceneSingleton.NativeFieldInfoPtr_VideoFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoFile");
		SceneSingleton.NativeFieldInfoPtr_VideoLoadRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoLoadRequest");
		SceneSingleton.NativeFieldInfoPtr_SaberLoadRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberLoadRequest");
		SceneSingleton.NativeFieldInfoPtr_TextureLoadRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLoadRequest");
		SceneSingleton.NativeFieldInfoPtr_BackgroundLoadRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundLoadRequest");
		SceneSingleton.NativeFieldInfoPtr_LoadVideoUnity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LoadVideoUnity");
		SceneSingleton.NativeFieldInfoPtr_LoadSaberUnity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LoadSaberUnity");
		SceneSingleton.NativeFieldInfoPtr_LoadTextureUnity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LoadTextureUnity");
		SceneSingleton.NativeFieldInfoPtr_LoadBackgroundUnity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LoadBackgroundUnity");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureFile");
		SceneSingleton.NativeFieldInfoPtr_BackgroundFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundFile");
		SceneSingleton.NativeFieldInfoPtr_TempoOverrideOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TempoOverrideOn");
		SceneSingleton.NativeFieldInfoPtr_TempoBPM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TempoBPM");
		SceneSingleton.NativeFieldInfoPtr_CameraOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraOpacity");
		SceneSingleton.NativeFieldInfoPtr_CameraScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraScale");
		SceneSingleton.NativeFieldInfoPtr_CameraRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraRotation");
		SceneSingleton.NativeFieldInfoPtr_CameraDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraDistortion");
		SceneSingleton.NativeFieldInfoPtr_CameraCropTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraCropTop");
		SceneSingleton.NativeFieldInfoPtr_CameraCropBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraCropBottom");
		SceneSingleton.NativeFieldInfoPtr_CameraCropLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraCropLeft");
		SceneSingleton.NativeFieldInfoPtr_CameraCropRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraCropRight");
		SceneSingleton.NativeFieldInfoPtr_CameraPositionTopBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraPositionTopBottom");
		SceneSingleton.NativeFieldInfoPtr_CameraPositionLeftRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraPositionLeftRight");
		SceneSingleton.NativeFieldInfoPtr_CameraBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraBrightness");
		SceneSingleton.NativeFieldInfoPtr_CameraContrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraContrast");
		SceneSingleton.NativeFieldInfoPtr_CameraHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraHue");
		SceneSingleton.NativeFieldInfoPtr_CameraSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraSaturation");
		SceneSingleton.NativeFieldInfoPtr_CameraExposureBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraExposureBias");
		SceneSingleton.NativeFieldInfoPtr_CameraExposureMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraExposureMode");
		SceneSingleton.NativeFieldInfoPtr_CameraZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraZoom");
		SceneSingleton.NativeFieldInfoPtr_CameraOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraOrder");
		SceneSingleton.NativeFieldInfoPtr_CameraFramework = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraFramework");
		SceneSingleton.NativeFieldInfoPtr_CameraResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraResolution");
		SceneSingleton.NativeFieldInfoPtr_CameraFramerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraFramerate");
		SceneSingleton.NativeFieldInfoPtr_Keyboard3DOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Keyboard3DOn");
		SceneSingleton.NativeFieldInfoPtr_videoAudioRenderTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "videoAudioRenderTimeOffset");
		SceneSingleton.NativeFieldInfoPtr_SyncWindowLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SyncWindowLength");
		SceneSingleton.NativeFieldInfoPtr_AutoSyncThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AutoSyncThreshold");
		SceneSingleton.NativeFieldInfoPtr_SyncerOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SyncerOpen");
		SceneSingleton.NativeFieldInfoPtr_VideoWaveformClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoWaveformClip");
		SceneSingleton.NativeFieldInfoPtr_VideoWaveformSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoWaveformSamples");
		SceneSingleton.NativeFieldInfoPtr_AudioWaveformSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AudioWaveformSamples");
		SceneSingleton.NativeFieldInfoPtr_VideoSoundOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoSoundOn");
		SceneSingleton.NativeFieldInfoPtr_VideoOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoOpacity");
		SceneSingleton.NativeFieldInfoPtr_VideoScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoScale");
		SceneSingleton.NativeFieldInfoPtr_VideoRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoRotation");
		SceneSingleton.NativeFieldInfoPtr_VideoDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoDistortion");
		SceneSingleton.NativeFieldInfoPtr_VideoCropTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoCropTop");
		SceneSingleton.NativeFieldInfoPtr_VideoCropBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoCropBottom");
		SceneSingleton.NativeFieldInfoPtr_VideoCropLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoCropLeft");
		SceneSingleton.NativeFieldInfoPtr_VideoCropRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoCropRight");
		SceneSingleton.NativeFieldInfoPtr_VideoBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoBrightness");
		SceneSingleton.NativeFieldInfoPtr_VideoContrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoContrast");
		SceneSingleton.NativeFieldInfoPtr_VideoHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoHue");
		SceneSingleton.NativeFieldInfoPtr_VideoSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoSaturation");
		SceneSingleton.NativeFieldInfoPtr_VideoTransformBoxOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoTransformBoxOn");
		SceneSingleton.NativeFieldInfoPtr_AlignGuideOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AlignGuideOn");
		SceneSingleton.NativeFieldInfoPtr_VideoPositionTopBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoPositionTopBottom");
		SceneSingleton.NativeFieldInfoPtr_VideoPositionLeftRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoPositionLeftRight");
		SceneSingleton.NativeFieldInfoPtr_videoTimeSmallOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "videoTimeSmallOffset");
		SceneSingleton.NativeFieldInfoPtr_videoTimeLargeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "videoTimeLargeOffset");
		SceneSingleton.NativeFieldInfoPtr_VideoTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoTimeOffset");
		SceneSingleton.NativeFieldInfoPtr_audioTimeSmallOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "audioTimeSmallOffset");
		SceneSingleton.NativeFieldInfoPtr_audioTimeLargeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "audioTimeLargeOffset");
		SceneSingleton.NativeFieldInfoPtr_AudioTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AudioTimeOffset");
		SceneSingleton.NativeFieldInfoPtr_MIDIReverbTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIReverbTime");
		SceneSingleton.NativeFieldInfoPtr_MIDIReverbMix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIReverbMix");
		SceneSingleton.NativeFieldInfoPtr_saveFilesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "saveFilesList");
		SceneSingleton.NativeFieldInfoPtr_sampleSaveFiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "sampleSaveFiles");
		SceneSingleton.NativeFieldInfoPtr_pieceNamesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "pieceNamesList");
		SceneSingleton.NativeFieldInfoPtr_piecesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "piecesList");
		SceneSingleton.NativeFieldInfoPtr_selectedSaveIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "selectedSaveIndex");
		SceneSingleton.NativeFieldInfoPtr_selectedPieceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "selectedPieceIndex");
		SceneSingleton.NativeFieldInfoPtr_Title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Title");
		SceneSingleton.NativeFieldInfoPtr_Composer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Composer");
		SceneSingleton.NativeFieldInfoPtr_LoadSamplePieces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LoadSamplePieces");
		SceneSingleton.NativeFieldInfoPtr_ShowWelcomeAtLaunch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ShowWelcomeAtLaunch");
		SceneSingleton.NativeFieldInfoPtr_AnimationDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AnimationDirection");
		SceneSingleton.NativeFieldInfoPtr_BackgroundOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundOn");
		SceneSingleton.NativeFieldInfoPtr_BackgroundType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundType");
		SceneSingleton.NativeFieldInfoPtr_BackgroundColorOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundColorOn");
		SceneSingleton.NativeFieldInfoPtr_BackgroundChangesColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundChangesColor");
		SceneSingleton.NativeFieldInfoPtr_ClickCreatesNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ClickCreatesNote");
		SceneSingleton.NativeFieldInfoPtr_MIDIEditingOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIEditingOn");
		SceneSingleton.NativeFieldInfoPtr_AddNotesOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AddNotesOn");
		SceneSingleton.NativeFieldInfoPtr_ColorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ColorMode");
		SceneSingleton.NativeFieldInfoPtr_NoteStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteStyle");
		SceneSingleton.NativeFieldInfoPtr_NoteDimensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteDimensions");
		SceneSingleton.NativeFieldInfoPtr_NoteShape3D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteShape3D");
		SceneSingleton.NativeFieldInfoPtr_NoteSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteSize");
		SceneSingleton.NativeFieldInfoPtr_NoteMinimumLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteMinimumLength");
		SceneSingleton.NativeFieldInfoPtr_WhiteBlackWidthRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "WhiteBlackWidthRatio");
		SceneSingleton.NativeFieldInfoPtr_NoteCornerRoundness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteCornerRoundness");
		SceneSingleton.NativeFieldInfoPtr_NoteEdgeWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteEdgeWidth");
		SceneSingleton.NativeFieldInfoPtr_NoteOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteOpacity");
		SceneSingleton.NativeFieldInfoPtr_NotePositionDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NotePositionDistortion");
		SceneSingleton.NativeFieldInfoPtr_NoteDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteDepth");
		SceneSingleton.NativeFieldInfoPtr_BumpTextureScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BumpTextureScale");
		SceneSingleton.NativeFieldInfoPtr_BlackKeyDarkness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BlackKeyDarkness");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureReflectionOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureReflectionOn");
		SceneSingleton.NativeFieldInfoPtr_NoteColorReflectionsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteColorReflectionsOn");
		SceneSingleton.NativeFieldInfoPtr_NoteReflectivity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteReflectivity");
		SceneSingleton.NativeFieldInfoPtr_ReflectionProbe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ReflectionProbe");
		SceneSingleton.NativeFieldInfoPtr_SelectedNoteColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SelectedNoteColor");
		SceneSingleton.NativeFieldInfoPtr_BarLinesOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BarLinesOn");
		SceneSingleton.NativeFieldInfoPtr_BarLinesOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BarLinesOpacity");
		SceneSingleton.NativeFieldInfoPtr_BarLineWidthConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BarLineWidthConstant");
		SceneSingleton.NativeFieldInfoPtr_KeyGuidesOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyGuidesOn");
		SceneSingleton.NativeFieldInfoPtr_KeyGuidesOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyGuidesOpacity");
		SceneSingleton.NativeFieldInfoPtr_KeyLabelsMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyLabelsMode");
		SceneSingleton.NativeFieldInfoPtr_KeyLabelsOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyLabelsOpacity");
		SceneSingleton.NativeFieldInfoPtr_KeySignatureOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeySignatureOverride");
		SceneSingleton.NativeFieldInfoPtr_KeySignatureOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeySignatureOn");
		SceneSingleton.NativeFieldInfoPtr_TimeSignatureOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TimeSignatureOn");
		SceneSingleton.NativeFieldInfoPtr_AspectGuideOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AspectGuideOn");
		SceneSingleton.NativeFieldInfoPtr_GradientDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GradientDirection");
		SceneSingleton.NativeFieldInfoPtr_GradientAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GradientAngle");
		SceneSingleton.NativeFieldInfoPtr_pianoRollMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "pianoRollMode");
		SceneSingleton.NativeFieldInfoPtr_SustainHoldOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SustainHoldOn");
		SceneSingleton.NativeFieldInfoPtr_KeyboardSustainHoldOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardSustainHoldOn");
		SceneSingleton.NativeFieldInfoPtr_KeyboardOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardOn");
		SceneSingleton.NativeFieldInfoPtr_KeyTextureOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyTextureOn");
		SceneSingleton.NativeFieldInfoPtr_NoteLabelsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLabelsOn");
		SceneSingleton.NativeFieldInfoPtr_NoteLabelType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLabelType");
		SceneSingleton.NativeFieldInfoPtr_NoteLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLabelSize");
		SceneSingleton.NativeFieldInfoPtr_NoteLabelOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLabelOpacity");
		SceneSingleton.NativeFieldInfoPtr_NoteLabelSizeRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLabelSizeRatio");
		SceneSingleton.NativeFieldInfoPtr_ParticlesOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticlesOn");
		SceneSingleton.NativeFieldInfoPtr_MainParticlesOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MainParticlesOn");
		SceneSingleton.NativeFieldInfoPtr_ParticleStreakletsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleStreakletsOn");
		SceneSingleton.NativeFieldInfoPtr_ParticleSmokeOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ParticleSmokeOn");
		SceneSingleton.NativeFieldInfoPtr_LightsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightsOn");
		SceneSingleton.NativeFieldInfoPtr_LightGlowOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightGlowOn");
		SceneSingleton.NativeFieldInfoPtr_LightRaysOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightRaysOn");
		SceneSingleton.NativeFieldInfoPtr_BrightCenterLightsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BrightCenterLightsOn");
		SceneSingleton.NativeFieldInfoPtr_LightGlowScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightGlowScale");
		SceneSingleton.NativeFieldInfoPtr_LightGlowStrength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightGlowStrength");
		SceneSingleton.NativeFieldInfoPtr_LightRayOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightRayOpacity");
		SceneSingleton.NativeFieldInfoPtr_BrightCenterScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BrightCenterScale");
		SceneSingleton.NativeFieldInfoPtr_BrightCenterOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BrightCenterOpacity");
		SceneSingleton.NativeFieldInfoPtr_LightsAboveVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightsAboveVideo");
		SceneSingleton.NativeFieldInfoPtr_ArtificialShadowsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ArtificialShadowsOn");
		SceneSingleton.NativeFieldInfoPtr_KeyLabelsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyLabelsOn");
		SceneSingleton.NativeFieldInfoPtr_GlowMasterOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GlowMasterOn");
		SceneSingleton.NativeFieldInfoPtr_NoteGlowOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteGlowOn");
		SceneSingleton.NativeFieldInfoPtr_GlowBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GlowBrightness");
		SceneSingleton.NativeFieldInfoPtr_GlowIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GlowIntensity");
		SceneSingleton.NativeFieldInfoPtr_GlowScatter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GlowScatter");
		SceneSingleton.NativeFieldInfoPtr_GlowOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GlowOpacity");
		SceneSingleton.NativeFieldInfoPtr_GlowSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GlowSize");
		SceneSingleton.NativeFieldInfoPtr_BloomOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BloomOn");
		SceneSingleton.NativeFieldInfoPtr_BloomIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BloomIntensity");
		SceneSingleton.NativeFieldInfoPtr_BloomScatter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BloomScatter");
		SceneSingleton.NativeFieldInfoPtr_BloomThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BloomThreshold");
		SceneSingleton.NativeFieldInfoPtr_BloomAffectsParticles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BloomAffectsParticles");
		SceneSingleton.NativeFieldInfoPtr_NoteOutlineOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteOutlineOn");
		SceneSingleton.NativeFieldInfoPtr_KeyboardSaberOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardSaberOn");
		SceneSingleton.NativeFieldInfoPtr_KeyboardSaberTurningOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardSaberTurningOn");
		SceneSingleton.NativeFieldInfoPtr_OutlineWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "OutlineWidth");
		SceneSingleton.NativeFieldInfoPtr_OutlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "OutlineColor");
		SceneSingleton.NativeFieldInfoPtr_OutlineDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "OutlineDepth");
		SceneSingleton.NativeFieldInfoPtr_OutlineBlend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "OutlineBlend");
		SceneSingleton.NativeFieldInfoPtr_OutlineBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "OutlineBrightness");
		SceneSingleton.NativeFieldInfoPtr_NoteLight1On = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight1On");
		SceneSingleton.NativeFieldInfoPtr_NoteLight1Intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight1Intensity");
		SceneSingleton.NativeFieldInfoPtr_NoteLight1AngleX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight1AngleX");
		SceneSingleton.NativeFieldInfoPtr_NoteLight1AngleY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight1AngleY");
		SceneSingleton.NativeFieldInfoPtr_NoteLight2On = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight2On");
		SceneSingleton.NativeFieldInfoPtr_NoteLight2Intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight2Intensity");
		SceneSingleton.NativeFieldInfoPtr_NoteLight2AngleX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight2AngleX");
		SceneSingleton.NativeFieldInfoPtr_NoteLight2AngleY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLight2AngleY");
		SceneSingleton.NativeFieldInfoPtr_NoteLightAmbient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteLightAmbient");
		SceneSingleton.NativeFieldInfoPtr_SaberVideoFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberVideoFile");
		SceneSingleton.NativeFieldInfoPtr_keyHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "keyHue");
		SceneSingleton.NativeFieldInfoPtr_undoHistory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "undoHistory");
		SceneSingleton.NativeFieldInfoPtr_PitchColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PitchColors");
		SceneSingleton.NativeFieldInfoPtr_TrackColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TrackColors");
		SceneSingleton.NativeFieldInfoPtr_UseChannelForTrackColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseChannelForTrackColor");
		SceneSingleton.NativeFieldInfoPtr_NumberOfTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NumberOfTracks");
		SceneSingleton.NativeFieldInfoPtr_NumberOfGradientColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NumberOfGradientColors");
		SceneSingleton.NativeFieldInfoPtr_TrackColorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TrackColorMode");
		SceneSingleton.NativeFieldInfoPtr_RandomTrackColorOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RandomTrackColorOn");
		SceneSingleton.NativeFieldInfoPtr_TrackDividePoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TrackDividePoints");
		SceneSingleton.NativeFieldInfoPtr_BackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundColor");
		SceneSingleton.NativeFieldInfoPtr_KeyColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyColor");
		SceneSingleton.NativeFieldInfoPtr_SaberColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberColor");
		SceneSingleton.NativeFieldInfoPtr_dynamicColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "dynamicColor");
		SceneSingleton.NativeFieldInfoPtr_CustomSaberColorOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CustomSaberColorOn");
		SceneSingleton.NativeFieldInfoPtr_SaberPositionX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberPositionX");
		SceneSingleton.NativeFieldInfoPtr_SaberScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberScale");
		SceneSingleton.NativeFieldInfoPtr_ColorSaveActiveIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ColorSaveActiveIndex");
		SceneSingleton.NativeFieldInfoPtr_ColorSaves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ColorSaves");
		SceneSingleton.NativeFieldInfoPtr_colorBrightnessFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "colorBrightnessFactor");
		SceneSingleton.NativeFieldInfoPtr_colorDarknessFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "colorDarknessFactor");
		SceneSingleton.NativeFieldInfoPtr_GradientColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GradientColors");
		SceneSingleton.NativeFieldInfoPtr_GradientPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GradientPoints");
		SceneSingleton.NativeFieldInfoPtr_gradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "gradient");
		SceneSingleton.NativeFieldInfoPtr_PaletteGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PaletteGradient");
		SceneSingleton.NativeFieldInfoPtr_SaberGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SaberGradient");
		SceneSingleton.NativeFieldInfoPtr_KeyboardGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyboardGradient");
		SceneSingleton.NativeFieldInfoPtr_channelColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "channelColors");
		SceneSingleton.NativeFieldInfoPtr_colorByChannelMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "colorByChannelMode");
		SceneSingleton.NativeFieldInfoPtr_Key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Key");
		SceneSingleton.NativeFieldInfoPtr_KeyQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KeyQuality");
		SceneSingleton.NativeFieldInfoPtr_AtonalAccidentals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AtonalAccidentals");
		SceneSingleton.NativeFieldInfoPtr_undoHistoryIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "undoHistoryIndex");
		SceneSingleton.NativeFieldInfoPtr_keyboardReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "keyboardReady");
		SceneSingleton.NativeFieldInfoPtr_PitchDetectionOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PitchDetectionOn");
		SceneSingleton.NativeFieldInfoPtr_videoCaptureCam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "videoCaptureCam");
		SceneSingleton.NativeFieldInfoPtr_UseMovieCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseMovieCapture");
		SceneSingleton.NativeFieldInfoPtr_UseAVProVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseAVProVideo");
		SceneSingleton.NativeFieldInfoPtr_UseTextureFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseTextureFrameCount");
		SceneSingleton.NativeFieldInfoPtr_UseAVProSeekCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseAVProSeekCompleted");
		SceneSingleton.NativeFieldInfoPtr_UseAVProCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseAVProCamera");
		SceneSingleton.NativeFieldInfoPtr_AVProVideoAllowed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AVProVideoAllowed");
		SceneSingleton.NativeFieldInfoPtr_UseMIDIJack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseMIDIJack");
		SceneSingleton.NativeFieldInfoPtr_LiveMIDIDelayOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LiveMIDIDelayOn");
		SceneSingleton.NativeFieldInfoPtr_LiveMIDIDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LiveMIDIDelay");
		SceneSingleton.NativeFieldInfoPtr_MIDIVelocityBoostOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIVelocityBoostOn");
		SceneSingleton.NativeFieldInfoPtr_MIDIVelocityBoost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIVelocityBoost");
		SceneSingleton.NativeFieldInfoPtr_RenderVolumeBoost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderVolumeBoost");
		SceneSingleton.NativeFieldInfoPtr_RecordMIDI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RecordMIDI");
		SceneSingleton.NativeFieldInfoPtr_RecordAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RecordAudio");
		SceneSingleton.NativeFieldInfoPtr_RecordVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RecordVideo");
		SceneSingleton.NativeFieldInfoPtr_captureVideoByTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "captureVideoByTrack");
		SceneSingleton.NativeFieldInfoPtr_videoMicEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "videoMicEnabled");
		SceneSingleton.NativeFieldInfoPtr_isRecording = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "isRecording");
		SceneSingleton.NativeFieldInfoPtr_isRecordingVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "isRecordingVideo");
		SceneSingleton.NativeFieldInfoPtr_isCreatingVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "isCreatingVideo");
		SceneSingleton.NativeFieldInfoPtr_recordCanceled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "recordCanceled");
		SceneSingleton.NativeFieldInfoPtr_RenderAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderAudio");
		SceneSingleton.NativeFieldInfoPtr_renderAudioFirst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "renderAudioFirst");
		SceneSingleton.NativeFieldInfoPtr_exportAudioWav = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "exportAudioWav");
		SceneSingleton.NativeFieldInfoPtr_isRenderingVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "isRenderingVideo");
		SceneSingleton.NativeFieldInfoPtr_isRenderingAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "isRenderingAudio");
		SceneSingleton.NativeFieldInfoPtr_ShowRenderPreview = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ShowRenderPreview");
		SceneSingleton.NativeFieldInfoPtr_MIDIEditorVideoOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDIEditorVideoOn");
		SceneSingleton.NativeFieldInfoPtr_VideoRendererEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoRendererEnabled");
		SceneSingleton.NativeFieldInfoPtr_CameraViewOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "CameraViewOn");
		SceneSingleton.NativeFieldInfoPtr_AspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AspectRatio");
		SceneSingleton.NativeFieldInfoPtr_RenderAspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderAspectRatio");
		SceneSingleton.NativeFieldInfoPtr_Resolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Resolution");
		SceneSingleton.NativeFieldInfoPtr_useBackingScaleFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "useBackingScaleFactor");
		SceneSingleton.NativeFieldInfoPtr_Framerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Framerate");
		SceneSingleton.NativeFieldInfoPtr_perfectCaptureOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "perfectCaptureOn");
		SceneSingleton.NativeFieldInfoPtr_RenderFramerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderFramerate");
		SceneSingleton.NativeFieldInfoPtr_currentFramerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "currentFramerate");
		SceneSingleton.NativeFieldInfoPtr_VideoResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoResolution");
		SceneSingleton.NativeFieldInfoPtr_videoWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "videoWidth");
		SceneSingleton.NativeFieldInfoPtr_videoHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "videoHeight");
		SceneSingleton.NativeFieldInfoPtr_VideoQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoQuality");
		SceneSingleton.NativeFieldInfoPtr_VideoBitrate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoBitrate");
		SceneSingleton.NativeFieldInfoPtr_RenderVideoCodec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderVideoCodec");
		SceneSingleton.NativeFieldInfoPtr_RenderTransparent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderTransparent");
		SceneSingleton.NativeFieldInfoPtr_RenderAudioCodec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderAudioCodec");
		SceneSingleton.NativeFieldInfoPtr_RenderExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderExtension");
		SceneSingleton.NativeFieldInfoPtr_VideoCodecsMac = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoCodecsMac");
		SceneSingleton.NativeFieldInfoPtr_VideoCodecsWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VideoCodecsWindows");
		SceneSingleton.NativeFieldInfoPtr_AudioCodecsMac = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AudioCodecsMac");
		SceneSingleton.NativeFieldInfoPtr_AudioCodecsWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AudioCodecsWindows");
		SceneSingleton.NativeFieldInfoPtr_RenderExtensionsMac = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderExtensionsMac");
		SceneSingleton.NativeFieldInfoPtr_RenderExtensionsWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RenderExtensionsWindows");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureOn");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureOpacity");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureBlendColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureBlendColor");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureScale");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureRotation");
		SceneSingleton.NativeFieldInfoPtr_NoteTexturePositionTopBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTexturePositionTopBottom");
		SceneSingleton.NativeFieldInfoPtr_NoteTexturePositionLeftRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTexturePositionLeftRight");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureBrightness");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureContrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureContrast");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureHue");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureSaturation");
		SceneSingleton.NativeFieldInfoPtr_NoteTextureMirroring = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NoteTextureMirroring");
		SceneSingleton.NativeFieldInfoPtr_TextureMovesWithNotes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureMovesWithNotes");
		SceneSingleton.NativeFieldInfoPtr_RandomizeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RandomizeTexture");
		SceneSingleton.NativeFieldInfoPtr_TextureType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureType");
		SceneSingleton.NativeFieldInfoPtr_TextureDensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureDensity");
		SceneSingleton.NativeFieldInfoPtr_TextureSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureSpeed");
		SceneSingleton.NativeFieldInfoPtr_TextureClarity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureClarity");
		SceneSingleton.NativeFieldInfoPtr_TextureTransparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureTransparency");
		SceneSingleton.NativeFieldInfoPtr_TextureQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureQuality");
		SceneSingleton.NativeFieldInfoPtr_TextureEmbossOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureEmbossOn");
		SceneSingleton.NativeFieldInfoPtr_TextureEmbossBlur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureEmbossBlur");
		SceneSingleton.NativeFieldInfoPtr_TextureEmbossDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureEmbossDepth");
		SceneSingleton.NativeFieldInfoPtr_TextureOriginalOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureOriginalOpacity");
		SceneSingleton.NativeFieldInfoPtr_TextureCutOutOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureCutOutOn");
		SceneSingleton.NativeFieldInfoPtr_TextureCutOutThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureCutOutThreshold");
		SceneSingleton.NativeFieldInfoPtr_TextureCutOutOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureCutOutOpacity");
		SceneSingleton.NativeFieldInfoPtr_TextureLight1On = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight1On");
		SceneSingleton.NativeFieldInfoPtr_TextureLight1Intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight1Intensity");
		SceneSingleton.NativeFieldInfoPtr_TextureLight1AngleX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight1AngleX");
		SceneSingleton.NativeFieldInfoPtr_TextureLight1AngleY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight1AngleY");
		SceneSingleton.NativeFieldInfoPtr_TextureLight2On = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight2On");
		SceneSingleton.NativeFieldInfoPtr_TextureLight2Intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight2Intensity");
		SceneSingleton.NativeFieldInfoPtr_TextureLight2AngleX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight2AngleX");
		SceneSingleton.NativeFieldInfoPtr_TextureLight2AngleY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLight2AngleY");
		SceneSingleton.NativeFieldInfoPtr_TextureLightAmbient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TextureLightAmbient");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageOn");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageOpacity");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageScale");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageRotation");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImagePositionTopBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImagePositionTopBottom");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImagePositionLeftRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImagePositionLeftRight");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageBrightness");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageContrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageContrast");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageHue");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageSaturation");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageCropTop");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageCropBottom");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageCropLeft");
		SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackgroundImageCropRight");
		SceneSingleton.NativeFieldInfoPtr_PerformanceVideoOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PerformanceVideoOn");
		SceneSingleton.NativeFieldInfoPtr_saberPlaybackSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "saberPlaybackSpeed");
		SceneSingleton.NativeFieldInfoPtr_particleSimulationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "particleSimulationSpeed");
		SceneSingleton.NativeFieldInfoPtr_MIDISound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MIDISound");
		SceneSingleton.NativeFieldInfoPtr_NotesOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NotesOn");
		SceneSingleton.NativeFieldInfoPtr_NotesPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NotesPosition");
		SceneSingleton.NativeFieldInfoPtr_EditorColorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "EditorColorMode");
		SceneSingleton.NativeFieldInfoPtr_EditorInterfacePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "EditorInterfacePosition");
		SceneSingleton.NativeFieldInfoPtr_visualizationPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "visualizationPlaying");
		SceneSingleton.NativeFieldInfoPtr_VisualizationWasPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "VisualizationWasPlaying");
		SceneSingleton.NativeFieldInfoPtr_playing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "playing");
		SceneSingleton.NativeFieldInfoPtr_wasPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "wasPlaying");
		SceneSingleton.NativeFieldInfoPtr_continuePlayingStored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "continuePlayingStored");
		SceneSingleton.NativeFieldInfoPtr_PlayExternalNotes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PlayExternalNotes");
		SceneSingleton.NativeFieldInfoPtr_LowAChangesPiece = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LowAChangesPiece");
		SceneSingleton.NativeFieldInfoPtr_ClickChangesPiece = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ClickChangesPiece");
		SceneSingleton.NativeFieldInfoPtr_mainCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "mainCamera");
		SceneSingleton.NativeFieldInfoPtr_overlayCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "overlayCamera");
		SceneSingleton.NativeFieldInfoPtr_UniversalRenderDataMain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UniversalRenderDataMain");
		SceneSingleton.NativeFieldInfoPtr_UniversalRenderDataBloom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UniversalRenderDataBloom");
		SceneSingleton.NativeFieldInfoPtr_ReflectorProbeObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ReflectorProbeObject");
		SceneSingleton.NativeFieldInfoPtr_PostProcessingVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PostProcessingVolume");
		SceneSingleton.NativeFieldInfoPtr_EditorCollider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "EditorCollider");
		SceneSingleton.NativeFieldInfoPtr_simpleIAPCanvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "simpleIAPCanvas");
		SceneSingleton.NativeFieldInfoPtr_AppleEnvironment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AppleEnvironment");
		SceneSingleton.NativeFieldInfoPtr_testWindowsPurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "testWindowsPurchases");
		SceneSingleton.NativeFieldInfoPtr_testOneTimePurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "testOneTimePurchases");
		SceneSingleton.NativeFieldInfoPtr_UsePabblyPurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UsePabblyPurchases");
		SceneSingleton.NativeFieldInfoPtr_UsePaypalPurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UsePaypalPurchases");
		SceneSingleton.NativeFieldInfoPtr_unlockedBuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "unlockedBuild");
		SceneSingleton.NativeFieldInfoPtr_screenshotBuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "screenshotBuild");
		SceneSingleton.NativeFieldInfoPtr_screenshotAspect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "screenshotAspect");
		SceneSingleton.NativeFieldInfoPtr_TutorialVideoBuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TutorialVideoBuild");
		SceneSingleton.NativeFieldInfoPtr_AppPreferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AppPreferences");
		SceneSingleton.NativeFieldInfoPtr_internetReachabilityVerifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "internetReachabilityVerifier");
		SceneSingleton.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KAMGLEOEINM");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "HLAFFHJIGDB");
		SceneSingleton.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "JKCHKAAHNFH");
		SceneSingleton.NativeFieldInfoPtr_field_Private_UnityWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "IOMICOAGEJK");
		SceneSingleton.NativeFieldInfoPtr_internetUnreachable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "internetUnreachable");
		SceneSingleton.NativeFieldInfoPtr_unreachableTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "unreachableTime");
		SceneSingleton.NativeFieldInfoPtr_maxUnreachableTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "maxUnreachableTime");
		SceneSingleton.NativeFieldInfoPtr_unreachableChecks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "unreachableChecks");
		SceneSingleton.NativeFieldInfoPtr_firstRun = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "firstRun");
		SceneSingleton.NativeFieldInfoPtr_parseInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "parseInitialized");
		SceneSingleton.NativeFieldInfoPtr_sceneInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "sceneInitialized");
		SceneSingleton.NativeFieldInfoPtr_versionInformation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "versionInformation");
		SceneSingleton.NativeFieldInfoPtr_IsArduinoBuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "IsArduinoBuild");
		SceneSingleton.NativeFieldInfoPtr_RecordDynamicColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RecordDynamicColor");
		SceneSingleton.NativeFieldInfoPtr_readDynamicColorFromPitchWheel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "readDynamicColorFromPitchWheel");
		SceneSingleton.NativeFieldInfoPtr_LightsAboveAndBelow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LightsAboveAndBelow");
		SceneSingleton.NativeFieldInfoPtr_LimitDynamicSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "LimitDynamicSaturation");
		SceneSingleton.NativeFieldInfoPtr_RandomChannelOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RandomChannelOut");
		SceneSingleton.NativeFieldInfoPtr_RandomNumberOfChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "RandomNumberOfChannels");
		SceneSingleton.NativeFieldInfoPtr_InstallDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "InstallDate");
		SceneSingleton.NativeFieldInfoPtr_NavigationPanelHeightDesktop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NavigationPanelHeightDesktop");
		SceneSingleton.NativeFieldInfoPtr_ButtonDesktopScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "ButtonDesktopScale");
		SceneSingleton.NativeFieldInfoPtr_BackButtonDesktopScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BackButtonDesktopScale");
		SceneSingleton.NativeFieldInfoPtr_TestMobileUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "TestMobileUI");
		SceneSingleton.NativeFieldInfoPtr_UseDesktopUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UseDesktopUI");
		SceneSingleton.NativeFieldInfoPtr_MinimizeVisualOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MinimizeVisualOn");
		SceneSingleton.NativeFieldInfoPtr_PresetCategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "PresetCategory");
		SceneSingleton.NativeFieldInfoPtr_stop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "stop");
		SceneSingleton.NativeFieldInfoPtr_SettingsPanelWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SettingsPanelWidth");
		SceneSingleton.NativeFieldInfoPtr_SettingsPanelRightWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "SettingsPanelRightWidth");
		SceneSingleton.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoInInUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "JCFKBFEIPLG");
		SceneSingleton.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AKEFALBMBOB");
		SceneSingleton.NativeFieldInfoPtr_cameraSizeScaler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "cameraSizeScaler");
		SceneSingleton.NativeFieldInfoPtr_MaxEditorSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "MaxEditorSpeed");
		SceneSingleton.NativeFieldInfoPtr_Scheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "Scheme");
		SceneSingleton.NativeFieldInfoPtr_UniquePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "UniquePath");
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669836);
		SceneSingleton.NativeMethodInfoPtr_UpdateWatermark_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669837);
		SceneSingleton.NativeMethodInfoPtr_Method_Public_ObjectPublicSiGLStFGICStPISiCoENUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669838);
		SceneSingleton.NativeMethodInfoPtr_ParseCurrentPiece_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669839);
		SceneSingleton.NativeMethodInfoPtr_AddUndoState_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669840);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669841);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_EnumNPublicSealedvaOfPeErMiNe6vUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669842);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669843);
		SceneSingleton.NativeMethodInfoPtr_remove_ScreenSizeChangeEvent_Public_rem_Void_MulticastDelegateNPublicSealedVoInInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669844);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669845);
		SceneSingleton.NativeMethodInfoPtr_UpdateUndoState_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669846);
		SceneSingleton.NativeMethodInfoPtr_SetFramerate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669847);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Static_set_Void_SceneSingleton_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669848);
		SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669849);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669850);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669851);
		SceneSingleton.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669852);
		SceneSingleton.NativeMethodInfoPtr_FirstRunSetAVProVideo_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669853);
		SceneSingleton.NativeMethodInfoPtr_FloatStagToColorArray_Public_Il2CppReferenceArray_1_Il2CppStructArray_1_Color_Il2CppReferenceArray_1_Il2CppReferenceArray_1_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669854);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669855);
		SceneSingleton.NativeMethodInfoPtr_CreateColorSave_Public_ObjectPublicSiGLStFGICStPISiCoENUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669856);
		SceneSingleton.NativeMethodInfoPtr_LoadPreferences_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669857);
		SceneSingleton.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669858);
		SceneSingleton.NativeMethodInfoPtr_InitializeInternetReachabilityVerifier_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669859);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669860);
		SceneSingleton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669861);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669862);
		SceneSingleton.NativeMethodInfoPtr_ChangeSaveFileTo_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669863);
		SceneSingleton.NativeMethodInfoPtr_RedoButtonAction_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669864);
		SceneSingleton.NativeMethodInfoPtr_SetAspect_Public_Void_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669865);
		SceneSingleton.NativeMethodInfoPtr_SetPhysicalAnimationSpeed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669866);
		SceneSingleton.NativeMethodInfoPtr_CustomReachabilityDelegate_Public_Boolean_UnityWebRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669867);
		SceneSingleton.NativeMethodInfoPtr_SavePiecesXML_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669868);
		SceneSingleton.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669869);
		SceneSingleton.NativeMethodInfoPtr_GetMinimized_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669870);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669871);
		SceneSingleton.NativeMethodInfoPtr_CopySampleFiles_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669872);
		SceneSingleton.NativeMethodInfoPtr_DeleteOldRenderFiles_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669873);
		SceneSingleton.NativeMethodInfoPtr_SliderEndDragAction_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669874);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669875);
		SceneSingleton.NativeMethodInfoPtr_FloatToColorArray_Public_Il2CppStructArray_1_Color_Il2CppReferenceArray_1_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669876);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669877);
		SceneSingleton.NativeMethodInfoPtr_CheckForReview_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669878);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669879);
		SceneSingleton.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669880);
		SceneSingleton.NativeMethodInfoPtr_GetUseAVProVideo_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669881);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669882);
		SceneSingleton.NativeMethodInfoPtr_CopySampleSave_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669883);
		SceneSingleton.NativeMethodInfoPtr_GetWK_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669884);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669885);
		SceneSingleton.NativeMethodInfoPtr_LoadUndoState_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669886);
		SceneSingleton.NativeMethodInfoPtr_Start_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669887);
		SceneSingleton.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669888);
		SceneSingleton.NativeMethodInfoPtr_LoadPiecesInSaveFile_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669889);
		SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669890);
		SceneSingleton.NativeMethodInfoPtr_LoadSampleSaveFiles_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669891);
		SceneSingleton.NativeMethodInfoPtr_SetBloom_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669892);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669893);
		SceneSingleton.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669894);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669895);
		SceneSingleton.NativeMethodInfoPtr_add_ScreenSizeChangeEvent_Public_add_Void_MulticastDelegateNPublicSealedVoInInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669896);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669897);
		SceneSingleton.NativeMethodInfoPtr_SetQualityLevel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669898);
		SceneSingleton.NativeMethodInfoPtr_GetNetTime_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669899);
		SceneSingleton.NativeMethodInfoPtr_SwitchResolution_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669900);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669901);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669902);
		SceneSingleton.NativeMethodInfoPtr_SetWatermarkPosition_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669903);
		SceneSingleton.NativeMethodInfoPtr_get_Instance_Public_Static_get_SceneSingleton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669904);
		SceneSingleton.NativeMethodInfoPtr_GetK_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669905);
		SceneSingleton.NativeMethodInfoPtr_ChangePieceTo_Public_IEnumerator_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669906);
		SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669907);
		SceneSingleton.NativeMethodInfoPtr_HandlePlatformSpecificPrefs_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669908);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669909);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669910);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669911);
		SceneSingleton.NativeMethodInfoPtr_UpdateVersionList_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669912);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_FileInformation_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669913);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669914);
		SceneSingleton.NativeMethodInfoPtr_ChangeColorSave_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669915);
		SceneSingleton.NativeMethodInfoPtr_Method_Private_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669916);
		SceneSingleton.NativeMethodInfoPtr_UndoButtonAction_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669917);
		SceneSingleton.NativeMethodInfoPtr_LoadSaveFiles_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669918);
		SceneSingleton.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669919);
		SceneSingleton.NativeMethodInfoPtr_SetVideoResolution_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, 100669920);
	}

	// Token: 0x060026DE RID: 9950 RVA: 0x000057FC File Offset: 0x000039FC
	public SceneSingleton(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170006BD RID: 1725
	// (get) Token: 0x060026DF RID: 9951 RVA: 0x000DC760 File Offset: 0x000DA960
	// (set) Token: 0x060026E0 RID: 9952 RVA: 0x000DC78B File Offset: 0x000DA98B
	public unsafe static SceneSingleton field_Private_Static_SceneSingleton_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(SceneSingleton.NativeFieldInfoPtr_field_Private_Static_SceneSingleton_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(SceneSingleton.NativeFieldInfoPtr_field_Private_Static_SceneSingleton_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006BE RID: 1726
	// (get) Token: 0x060026E1 RID: 9953 RVA: 0x000DC7A0 File Offset: 0x000DA9A0
	// (set) Token: 0x060026E2 RID: 9954 RVA: 0x000DC7CB File Offset: 0x000DA9CB
	public unsafe static SceneSingleton field_Private_Static_SceneSingleton_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(SceneSingleton.NativeFieldInfoPtr_field_Private_Static_SceneSingleton_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(SceneSingleton.NativeFieldInfoPtr_field_Private_Static_SceneSingleton_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006BF RID: 1727
	// (get) Token: 0x060026E3 RID: 9955 RVA: 0x000DC7E0 File Offset: 0x000DA9E0
	// (set) Token: 0x060026E4 RID: 9956 RVA: 0x000DC814 File Offset: 0x000DAA14
	public unsafe Account Account
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Account);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Account), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C0 RID: 1728
	// (get) Token: 0x060026E5 RID: 9957 RVA: 0x000DC83C File Offset: 0x000DAA3C
	// (set) Token: 0x060026E6 RID: 9958 RVA: 0x000DC870 File Offset: 0x000DAA70
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C1 RID: 1729
	// (get) Token: 0x060026E7 RID: 9959 RVA: 0x000DC898 File Offset: 0x000DAA98
	// (set) Token: 0x060026E8 RID: 9960 RVA: 0x000DC8CC File Offset: 0x000DAACC
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C2 RID: 1730
	// (get) Token: 0x060026E9 RID: 9961 RVA: 0x000DC8F4 File Offset: 0x000DAAF4
	// (set) Token: 0x060026EA RID: 9962 RVA: 0x000DC928 File Offset: 0x000DAB28
	public unsafe NoteAnimation NoteAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C3 RID: 1731
	// (get) Token: 0x060026EB RID: 9963 RVA: 0x000DC950 File Offset: 0x000DAB50
	// (set) Token: 0x060026EC RID: 9964 RVA: 0x000DC984 File Offset: 0x000DAB84
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C4 RID: 1732
	// (get) Token: 0x060026ED RID: 9965 RVA: 0x000DC9AC File Offset: 0x000DABAC
	// (set) Token: 0x060026EE RID: 9966 RVA: 0x000DC9E0 File Offset: 0x000DABE0
	public unsafe ParticleAnimation ParticleAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C5 RID: 1733
	// (get) Token: 0x060026EF RID: 9967 RVA: 0x000DCA08 File Offset: 0x000DAC08
	// (set) Token: 0x060026F0 RID: 9968 RVA: 0x000DCA3C File Offset: 0x000DAC3C
	public unsafe NoteOperations NoteOperations
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteOperations);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteOperations>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteOperations), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C6 RID: 1734
	// (get) Token: 0x060026F1 RID: 9969 RVA: 0x000DCA64 File Offset: 0x000DAC64
	// (set) Token: 0x060026F2 RID: 9970 RVA: 0x000DCA98 File Offset: 0x000DAC98
	public unsafe Preferences Preferences
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Preferences);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Preferences>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Preferences), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006C7 RID: 1735
	// (get) Token: 0x060026F3 RID: 9971 RVA: 0x000DCAC0 File Offset: 0x000DACC0
	// (set) Token: 0x060026F4 RID: 9972 RVA: 0x000DCAE9 File Offset: 0x000DACE9
	public unsafe string versionNotes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_versionNotes);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_versionNotes), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170006C8 RID: 1736
	// (get) Token: 0x060026F5 RID: 9973 RVA: 0x000DCB10 File Offset: 0x000DAD10
	// (set) Token: 0x060026F6 RID: 9974 RVA: 0x000DCB39 File Offset: 0x000DAD39
	public unsafe string appVersion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_appVersion);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_appVersion), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170006C9 RID: 1737
	// (get) Token: 0x060026F7 RID: 9975 RVA: 0x000DCB60 File Offset: 0x000DAD60
	// (set) Token: 0x060026F8 RID: 9976 RVA: 0x000DCB89 File Offset: 0x000DAD89
	public unsafe string mostRecentVersion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_mostRecentVersion);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_mostRecentVersion), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170006CA RID: 1738
	// (get) Token: 0x060026F9 RID: 9977 RVA: 0x000DCBB0 File Offset: 0x000DADB0
	// (set) Token: 0x060026FA RID: 9978 RVA: 0x000DCBD8 File Offset: 0x000DADD8
	public unsafe bool updateAvailable
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_updateAvailable);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_updateAvailable)) = value;
		}
	}

	// Token: 0x170006CB RID: 1739
	// (get) Token: 0x060026FB RID: 9979 RVA: 0x000DCBFC File Offset: 0x000DADFC
	// (set) Token: 0x060026FC RID: 9980 RVA: 0x000DCC24 File Offset: 0x000DAE24
	public unsafe bool TooltipsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TooltipsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TooltipsOn)) = value;
		}
	}

	// Token: 0x170006CC RID: 1740
	// (get) Token: 0x060026FD RID: 9981 RVA: 0x000DCC48 File Offset: 0x000DAE48
	// (set) Token: 0x060026FE RID: 9982 RVA: 0x000DCC70 File Offset: 0x000DAE70
	public unsafe int RenderedVideos
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderedVideos);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderedVideos)) = value;
		}
	}

	// Token: 0x170006CD RID: 1741
	// (get) Token: 0x060026FF RID: 9983 RVA: 0x000DCC94 File Offset: 0x000DAE94
	// (set) Token: 0x06002700 RID: 9984 RVA: 0x000DCCBC File Offset: 0x000DAEBC
	public unsafe bool hasAskedForReview
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_hasAskedForReview);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_hasAskedForReview)) = value;
		}
	}

	// Token: 0x170006CE RID: 1742
	// (get) Token: 0x06002701 RID: 9985 RVA: 0x000DCCE0 File Offset: 0x000DAEE0
	// (set) Token: 0x06002702 RID: 9986 RVA: 0x000DCD14 File Offset: 0x000DAF14
	public unsafe GameObject AppRater
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AppRater);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AppRater), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006CF RID: 1743
	// (get) Token: 0x06002703 RID: 9987 RVA: 0x000DCD3C File Offset: 0x000DAF3C
	// (set) Token: 0x06002704 RID: 9988 RVA: 0x000DCD64 File Offset: 0x000DAF64
	public unsafe bool VFXEmittersOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VFXEmittersOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VFXEmittersOn)) = value;
		}
	}

	// Token: 0x170006D0 RID: 1744
	// (get) Token: 0x06002705 RID: 9989 RVA: 0x000DCD88 File Offset: 0x000DAF88
	// (set) Token: 0x06002706 RID: 9990 RVA: 0x000DCDB0 File Offset: 0x000DAFB0
	public unsafe bool PerlinTurbulenceOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PerlinTurbulenceOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PerlinTurbulenceOn)) = value;
		}
	}

	// Token: 0x170006D1 RID: 1745
	// (get) Token: 0x06002707 RID: 9991 RVA: 0x000DCDD4 File Offset: 0x000DAFD4
	// (set) Token: 0x06002708 RID: 9992 RVA: 0x000DCDFC File Offset: 0x000DAFFC
	public unsafe bool VFXSaberOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VFXSaberOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VFXSaberOn)) = value;
		}
	}

	// Token: 0x170006D2 RID: 1746
	// (get) Token: 0x06002709 RID: 9993 RVA: 0x000DCE20 File Offset: 0x000DB020
	// (set) Token: 0x0600270A RID: 9994 RVA: 0x000DCE48 File Offset: 0x000DB048
	public unsafe float AnimationSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AnimationSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AnimationSpeed)) = value;
		}
	}

	// Token: 0x170006D3 RID: 1747
	// (get) Token: 0x0600270B RID: 9995 RVA: 0x000DCE6C File Offset: 0x000DB06C
	// (set) Token: 0x0600270C RID: 9996 RVA: 0x000DCE94 File Offset: 0x000DB094
	public unsafe float animationSpeedFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationSpeedFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationSpeedFactor)) = value;
		}
	}

	// Token: 0x170006D4 RID: 1748
	// (get) Token: 0x0600270D RID: 9997 RVA: 0x000DCEB8 File Offset: 0x000DB0B8
	// (set) Token: 0x0600270E RID: 9998 RVA: 0x000DCEE0 File Offset: 0x000DB0E0
	public unsafe float physicalAnimationSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_physicalAnimationSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_physicalAnimationSpeed)) = value;
		}
	}

	// Token: 0x170006D5 RID: 1749
	// (get) Token: 0x0600270F RID: 9999 RVA: 0x000DCF04 File Offset: 0x000DB104
	// (set) Token: 0x06002710 RID: 10000 RVA: 0x000DCF2C File Offset: 0x000DB12C
	public unsafe float EditorZoom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorZoom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorZoom)) = value;
		}
	}

	// Token: 0x170006D6 RID: 1750
	// (get) Token: 0x06002711 RID: 10001 RVA: 0x000DCF50 File Offset: 0x000DB150
	// (set) Token: 0x06002712 RID: 10002 RVA: 0x000DCF84 File Offset: 0x000DB184
	public unsafe Purchaser purchaser
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_purchaser);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Purchaser>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_purchaser), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006D7 RID: 1751
	// (get) Token: 0x06002713 RID: 10003 RVA: 0x000DCFAC File Offset: 0x000DB1AC
	// (set) Token: 0x06002714 RID: 10004 RVA: 0x000DCFD4 File Offset: 0x000DB1D4
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x170006D8 RID: 1752
	// (get) Token: 0x06002715 RID: 10005 RVA: 0x000DCFF8 File Offset: 0x000DB1F8
	// (set) Token: 0x06002716 RID: 10006 RVA: 0x000DD020 File Offset: 0x000DB220
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x170006D9 RID: 1753
	// (get) Token: 0x06002717 RID: 10007 RVA: 0x000DD044 File Offset: 0x000DB244
	// (set) Token: 0x06002718 RID: 10008 RVA: 0x000DD06C File Offset: 0x000DB26C
	public unsafe float field_Private_Single_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_2)) = value;
		}
	}

	// Token: 0x170006DA RID: 1754
	// (get) Token: 0x06002719 RID: 10009 RVA: 0x000DD090 File Offset: 0x000DB290
	// (set) Token: 0x0600271A RID: 10010 RVA: 0x000DD0B8 File Offset: 0x000DB2B8
	public unsafe float field_Private_Single_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_3)) = value;
		}
	}

	// Token: 0x170006DB RID: 1755
	// (get) Token: 0x0600271B RID: 10011 RVA: 0x000DD0DC File Offset: 0x000DB2DC
	// (set) Token: 0x0600271C RID: 10012 RVA: 0x000DD104 File Offset: 0x000DB304
	public unsafe float field_Private_Single_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Single_4)) = value;
		}
	}

	// Token: 0x170006DC RID: 1756
	// (get) Token: 0x0600271D RID: 10013 RVA: 0x000DD128 File Offset: 0x000DB328
	// (set) Token: 0x0600271E RID: 10014 RVA: 0x000DD15C File Offset: 0x000DB35C
	public unsafe Il2CppStructArray<float> field_Private_Il2CppStructArray_1_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170006DD RID: 1757
	// (get) Token: 0x0600271F RID: 10015 RVA: 0x000DD184 File Offset: 0x000DB384
	// (set) Token: 0x06002720 RID: 10016 RVA: 0x000DD1AC File Offset: 0x000DB3AC
	public unsafe float sceneWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sceneWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sceneWidth)) = value;
		}
	}

	// Token: 0x170006DE RID: 1758
	// (get) Token: 0x06002721 RID: 10017 RVA: 0x000DD1D0 File Offset: 0x000DB3D0
	// (set) Token: 0x06002722 RID: 10018 RVA: 0x000DD1F8 File Offset: 0x000DB3F8
	public unsafe float sceneHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sceneHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sceneHeight)) = value;
		}
	}

	// Token: 0x170006DF RID: 1759
	// (get) Token: 0x06002723 RID: 10019 RVA: 0x000DD21C File Offset: 0x000DB41C
	// (set) Token: 0x06002724 RID: 10020 RVA: 0x000DD244 File Offset: 0x000DB444
	public unsafe float VisualizationAspectRatio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VisualizationAspectRatio);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VisualizationAspectRatio)) = value;
		}
	}

	// Token: 0x170006E0 RID: 1760
	// (get) Token: 0x06002725 RID: 10021 RVA: 0x000DD268 File Offset: 0x000DB468
	// (set) Token: 0x06002726 RID: 10022 RVA: 0x000DD290 File Offset: 0x000DB490
	public unsafe float animationWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationWidth)) = value;
		}
	}

	// Token: 0x170006E1 RID: 1761
	// (get) Token: 0x06002727 RID: 10023 RVA: 0x000DD2B4 File Offset: 0x000DB4B4
	// (set) Token: 0x06002728 RID: 10024 RVA: 0x000DD2DC File Offset: 0x000DB4DC
	public unsafe float animationHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationHeight)) = value;
		}
	}

	// Token: 0x170006E2 RID: 1762
	// (get) Token: 0x06002729 RID: 10025 RVA: 0x000DD300 File Offset: 0x000DB500
	// (set) Token: 0x0600272A RID: 10026 RVA: 0x000DD328 File Offset: 0x000DB528
	public unsafe float animationAspect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationAspect);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_animationAspect)) = value;
		}
	}

	// Token: 0x170006E3 RID: 1763
	// (get) Token: 0x0600272B RID: 10027 RVA: 0x000DD34C File Offset: 0x000DB54C
	// (set) Token: 0x0600272C RID: 10028 RVA: 0x000DD374 File Offset: 0x000DB574
	public unsafe float RenderEndPadding
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderEndPadding);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderEndPadding)) = value;
		}
	}

	// Token: 0x170006E4 RID: 1764
	// (get) Token: 0x0600272D RID: 10029 RVA: 0x000DD398 File Offset: 0x000DB598
	// (set) Token: 0x0600272E RID: 10030 RVA: 0x000DD3C0 File Offset: 0x000DB5C0
	public unsafe float pianoRollDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_pianoRollDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_pianoRollDelay)) = value;
		}
	}

	// Token: 0x170006E5 RID: 1765
	// (get) Token: 0x0600272F RID: 10031 RVA: 0x000DD3E4 File Offset: 0x000DB5E4
	// (set) Token: 0x06002730 RID: 10032 RVA: 0x000DD40C File Offset: 0x000DB60C
	public unsafe float PianoRollDistanceBuffer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PianoRollDistanceBuffer);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PianoRollDistanceBuffer)) = value;
		}
	}

	// Token: 0x170006E6 RID: 1766
	// (get) Token: 0x06002731 RID: 10033 RVA: 0x000DD430 File Offset: 0x000DB630
	// (set) Token: 0x06002732 RID: 10034 RVA: 0x000DD458 File Offset: 0x000DB658
	public unsafe float PianoRollBuffer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PianoRollBuffer);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PianoRollBuffer)) = value;
		}
	}

	// Token: 0x170006E7 RID: 1767
	// (get) Token: 0x06002733 RID: 10035 RVA: 0x000DD47C File Offset: 0x000DB67C
	// (set) Token: 0x06002734 RID: 10036 RVA: 0x000DD4A4 File Offset: 0x000DB6A4
	public unsafe float MIDIStartTimeBuffer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIStartTimeBuffer);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIStartTimeBuffer)) = value;
		}
	}

	// Token: 0x170006E8 RID: 1768
	// (get) Token: 0x06002735 RID: 10037 RVA: 0x000DD4C8 File Offset: 0x000DB6C8
	// (set) Token: 0x06002736 RID: 10038 RVA: 0x000DD4F0 File Offset: 0x000DB6F0
	public unsafe float keyboardWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyboardWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyboardWidth)) = value;
		}
	}

	// Token: 0x170006E9 RID: 1769
	// (get) Token: 0x06002737 RID: 10039 RVA: 0x000DD514 File Offset: 0x000DB714
	// (set) Token: 0x06002738 RID: 10040 RVA: 0x000DD53C File Offset: 0x000DB73C
	public unsafe float keyboardHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyboardHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyboardHeight)) = value;
		}
	}

	// Token: 0x170006EA RID: 1770
	// (get) Token: 0x06002739 RID: 10041 RVA: 0x000DD560 File Offset: 0x000DB760
	// (set) Token: 0x0600273A RID: 10042 RVA: 0x000DD588 File Offset: 0x000DB788
	public unsafe float KeyboardPosition
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardPosition);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardPosition)) = value;
		}
	}

	// Token: 0x170006EB RID: 1771
	// (get) Token: 0x0600273B RID: 10043 RVA: 0x000DD5AC File Offset: 0x000DB7AC
	// (set) Token: 0x0600273C RID: 10044 RVA: 0x000DD5D4 File Offset: 0x000DB7D4
	public unsafe float KeyboardHorizontalOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardHorizontalOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardHorizontalOffset)) = value;
		}
	}

	// Token: 0x170006EC RID: 1772
	// (get) Token: 0x0600273D RID: 10045 RVA: 0x000DD5F8 File Offset: 0x000DB7F8
	// (set) Token: 0x0600273E RID: 10046 RVA: 0x000DD620 File Offset: 0x000DB820
	public unsafe float KeyboardScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardScale)) = value;
		}
	}

	// Token: 0x170006ED RID: 1773
	// (get) Token: 0x0600273F RID: 10047 RVA: 0x000DD644 File Offset: 0x000DB844
	// (set) Token: 0x06002740 RID: 10048 RVA: 0x000DD66C File Offset: 0x000DB86C
	public unsafe float KeyboardOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardOpacity)) = value;
		}
	}

	// Token: 0x170006EE RID: 1774
	// (get) Token: 0x06002741 RID: 10049 RVA: 0x000DD690 File Offset: 0x000DB890
	// (set) Token: 0x06002742 RID: 10050 RVA: 0x000DD6B8 File Offset: 0x000DB8B8
	public unsafe float KeyboardBaseOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardBaseOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardBaseOpacity)) = value;
		}
	}

	// Token: 0x170006EF RID: 1775
	// (get) Token: 0x06002743 RID: 10051 RVA: 0x000DD6DC File Offset: 0x000DB8DC
	// (set) Token: 0x06002744 RID: 10052 RVA: 0x000DD704 File Offset: 0x000DB904
	public unsafe float KeyboardBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardBrightness)) = value;
		}
	}

	// Token: 0x170006F0 RID: 1776
	// (get) Token: 0x06002745 RID: 10053 RVA: 0x000DD728 File Offset: 0x000DB928
	// (set) Token: 0x06002746 RID: 10054 RVA: 0x000DD750 File Offset: 0x000DB950
	public unsafe bool BloomAffectsKeyboard
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomAffectsKeyboard);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomAffectsKeyboard)) = value;
		}
	}

	// Token: 0x170006F1 RID: 1777
	// (get) Token: 0x06002747 RID: 10055 RVA: 0x000DD774 File Offset: 0x000DB974
	// (set) Token: 0x06002748 RID: 10056 RVA: 0x000DD79C File Offset: 0x000DB99C
	public unsafe float ParticleOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleOpacity)) = value;
		}
	}

	// Token: 0x170006F2 RID: 1778
	// (get) Token: 0x06002749 RID: 10057 RVA: 0x000DD7C0 File Offset: 0x000DB9C0
	// (set) Token: 0x0600274A RID: 10058 RVA: 0x000DD7E8 File Offset: 0x000DB9E8
	public unsafe float ParticleLifetime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleLifetime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleLifetime)) = value;
		}
	}

	// Token: 0x170006F3 RID: 1779
	// (get) Token: 0x0600274B RID: 10059 RVA: 0x000DD80C File Offset: 0x000DBA0C
	// (set) Token: 0x0600274C RID: 10060 RVA: 0x000DD834 File Offset: 0x000DBA34
	public unsafe float ParticleBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleBrightness)) = value;
		}
	}

	// Token: 0x170006F4 RID: 1780
	// (get) Token: 0x0600274D RID: 10061 RVA: 0x000DD858 File Offset: 0x000DBA58
	// (set) Token: 0x0600274E RID: 10062 RVA: 0x000DD880 File Offset: 0x000DBA80
	public unsafe float ParticleCount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleCount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleCount)) = value;
		}
	}

	// Token: 0x170006F5 RID: 1781
	// (get) Token: 0x0600274F RID: 10063 RVA: 0x000DD8A4 File Offset: 0x000DBAA4
	// (set) Token: 0x06002750 RID: 10064 RVA: 0x000DD8CC File Offset: 0x000DBACC
	public unsafe float ParticleSmokeCount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSmokeCount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSmokeCount)) = value;
		}
	}

	// Token: 0x170006F6 RID: 1782
	// (get) Token: 0x06002751 RID: 10065 RVA: 0x000DD8F0 File Offset: 0x000DBAF0
	// (set) Token: 0x06002752 RID: 10066 RVA: 0x000DD918 File Offset: 0x000DBB18
	public unsafe float ParticleStreakletCount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleStreakletCount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleStreakletCount)) = value;
		}
	}

	// Token: 0x170006F7 RID: 1783
	// (get) Token: 0x06002753 RID: 10067 RVA: 0x000DD93C File Offset: 0x000DBB3C
	// (set) Token: 0x06002754 RID: 10068 RVA: 0x000DD964 File Offset: 0x000DBB64
	public unsafe float ParticleSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSize)) = value;
		}
	}

	// Token: 0x170006F8 RID: 1784
	// (get) Token: 0x06002755 RID: 10069 RVA: 0x000DD988 File Offset: 0x000DBB88
	// (set) Token: 0x06002756 RID: 10070 RVA: 0x000DD9B0 File Offset: 0x000DBBB0
	public unsafe float ParticleSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSpeed)) = value;
		}
	}

	// Token: 0x170006F9 RID: 1785
	// (get) Token: 0x06002757 RID: 10071 RVA: 0x000DD9D4 File Offset: 0x000DBBD4
	// (set) Token: 0x06002758 RID: 10072 RVA: 0x000DD9FC File Offset: 0x000DBBFC
	public unsafe float ParticleTurbulence
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleTurbulence);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleTurbulence)) = value;
		}
	}

	// Token: 0x170006FA RID: 1786
	// (get) Token: 0x06002759 RID: 10073 RVA: 0x000DDA20 File Offset: 0x000DBC20
	// (set) Token: 0x0600275A RID: 10074 RVA: 0x000DDA48 File Offset: 0x000DBC48
	public unsafe float TurbulenceX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceX);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceX)) = value;
		}
	}

	// Token: 0x170006FB RID: 1787
	// (get) Token: 0x0600275B RID: 10075 RVA: 0x000DDA6C File Offset: 0x000DBC6C
	// (set) Token: 0x0600275C RID: 10076 RVA: 0x000DDA94 File Offset: 0x000DBC94
	public unsafe float TurbulenceY
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceY);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceY)) = value;
		}
	}

	// Token: 0x170006FC RID: 1788
	// (get) Token: 0x0600275D RID: 10077 RVA: 0x000DDAB8 File Offset: 0x000DBCB8
	// (set) Token: 0x0600275E RID: 10078 RVA: 0x000DDAE0 File Offset: 0x000DBCE0
	public unsafe float TurbulenceZ
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceZ);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceZ)) = value;
		}
	}

	// Token: 0x170006FD RID: 1789
	// (get) Token: 0x0600275F RID: 10079 RVA: 0x000DDB04 File Offset: 0x000DBD04
	// (set) Token: 0x06002760 RID: 10080 RVA: 0x000DDB2C File Offset: 0x000DBD2C
	public unsafe float TurbulenceOctaves
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceOctaves);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceOctaves)) = value;
		}
	}

	// Token: 0x170006FE RID: 1790
	// (get) Token: 0x06002761 RID: 10081 RVA: 0x000DDB50 File Offset: 0x000DBD50
	// (set) Token: 0x06002762 RID: 10082 RVA: 0x000DDB78 File Offset: 0x000DBD78
	public unsafe float OctaveScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OctaveScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OctaveScale)) = value;
		}
	}

	// Token: 0x170006FF RID: 1791
	// (get) Token: 0x06002763 RID: 10083 RVA: 0x000DDB9C File Offset: 0x000DBD9C
	// (set) Token: 0x06002764 RID: 10084 RVA: 0x000DDBC4 File Offset: 0x000DBDC4
	public unsafe float OctaveMultiplier
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OctaveMultiplier);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OctaveMultiplier)) = value;
		}
	}

	// Token: 0x17000700 RID: 1792
	// (get) Token: 0x06002765 RID: 10085 RVA: 0x000DDBE8 File Offset: 0x000DBDE8
	// (set) Token: 0x06002766 RID: 10086 RVA: 0x000DDC10 File Offset: 0x000DBE10
	public unsafe float StreakletTurbulence
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletTurbulence);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletTurbulence)) = value;
		}
	}

	// Token: 0x17000701 RID: 1793
	// (get) Token: 0x06002767 RID: 10087 RVA: 0x000DDC34 File Offset: 0x000DBE34
	// (set) Token: 0x06002768 RID: 10088 RVA: 0x000DDC5C File Offset: 0x000DBE5C
	public unsafe float TurbulenceFrequency
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceFrequency);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceFrequency)) = value;
		}
	}

	// Token: 0x17000702 RID: 1794
	// (get) Token: 0x06002769 RID: 10089 RVA: 0x000DDC80 File Offset: 0x000DBE80
	// (set) Token: 0x0600276A RID: 10090 RVA: 0x000DDCA8 File Offset: 0x000DBEA8
	public unsafe float EvolutionSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EvolutionSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EvolutionSpeed)) = value;
		}
	}

	// Token: 0x17000703 RID: 1795
	// (get) Token: 0x0600276B RID: 10091 RVA: 0x000DDCCC File Offset: 0x000DBECC
	// (set) Token: 0x0600276C RID: 10092 RVA: 0x000DDCF4 File Offset: 0x000DBEF4
	public unsafe float ParticleSpread
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSpread);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSpread)) = value;
		}
	}

	// Token: 0x17000704 RID: 1796
	// (get) Token: 0x0600276D RID: 10093 RVA: 0x000DDD18 File Offset: 0x000DBF18
	// (set) Token: 0x0600276E RID: 10094 RVA: 0x000DDD40 File Offset: 0x000DBF40
	public unsafe float EmitterWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EmitterWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EmitterWidth)) = value;
		}
	}

	// Token: 0x17000705 RID: 1797
	// (get) Token: 0x0600276F RID: 10095 RVA: 0x000DDD64 File Offset: 0x000DBF64
	// (set) Token: 0x06002770 RID: 10096 RVA: 0x000DDD8C File Offset: 0x000DBF8C
	public unsafe float ParticleTwirl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleTwirl);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleTwirl)) = value;
		}
	}

	// Token: 0x17000706 RID: 1798
	// (get) Token: 0x06002771 RID: 10097 RVA: 0x000DDDB0 File Offset: 0x000DBFB0
	// (set) Token: 0x06002772 RID: 10098 RVA: 0x000DDDD8 File Offset: 0x000DBFD8
	public unsafe float TwirlVariance
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TwirlVariance);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TwirlVariance)) = value;
		}
	}

	// Token: 0x17000707 RID: 1799
	// (get) Token: 0x06002773 RID: 10099 RVA: 0x000DDDFC File Offset: 0x000DBFFC
	// (set) Token: 0x06002774 RID: 10100 RVA: 0x000DDE24 File Offset: 0x000DC024
	public unsafe float TurbulenceMovesWith
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceMovesWith);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TurbulenceMovesWith)) = value;
		}
	}

	// Token: 0x17000708 RID: 1800
	// (get) Token: 0x06002775 RID: 10101 RVA: 0x000DDE48 File Offset: 0x000DC048
	// (set) Token: 0x06002776 RID: 10102 RVA: 0x000DDE70 File Offset: 0x000DC070
	public unsafe bool MotionTrailOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MotionTrailOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MotionTrailOn)) = value;
		}
	}

	// Token: 0x17000709 RID: 1801
	// (get) Token: 0x06002777 RID: 10103 RVA: 0x000DDE94 File Offset: 0x000DC094
	// (set) Token: 0x06002778 RID: 10104 RVA: 0x000DDEBC File Offset: 0x000DC0BC
	public unsafe float LaunchSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LaunchSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LaunchSpeed)) = value;
		}
	}

	// Token: 0x1700070A RID: 1802
	// (get) Token: 0x06002779 RID: 10105 RVA: 0x000DDEE0 File Offset: 0x000DC0E0
	// (set) Token: 0x0600277A RID: 10106 RVA: 0x000DDF08 File Offset: 0x000DC108
	public unsafe float RandomizeDirection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomizeDirection);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomizeDirection)) = value;
		}
	}

	// Token: 0x1700070B RID: 1803
	// (get) Token: 0x0600277B RID: 10107 RVA: 0x000DDF2C File Offset: 0x000DC12C
	// (set) Token: 0x0600277C RID: 10108 RVA: 0x000DDF54 File Offset: 0x000DC154
	public unsafe float RandomizeSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomizeSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomizeSpeed)) = value;
		}
	}

	// Token: 0x1700070C RID: 1804
	// (get) Token: 0x0600277D RID: 10109 RVA: 0x000DDF78 File Offset: 0x000DC178
	// (set) Token: 0x0600277E RID: 10110 RVA: 0x000DDFA0 File Offset: 0x000DC1A0
	public unsafe float AirFriction
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AirFriction);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AirFriction)) = value;
		}
	}

	// Token: 0x1700070D RID: 1805
	// (get) Token: 0x0600277F RID: 10111 RVA: 0x000DDFC4 File Offset: 0x000DC1C4
	// (set) Token: 0x06002780 RID: 10112 RVA: 0x000DDFEC File Offset: 0x000DC1EC
	public unsafe float GravityCurl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GravityCurl);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GravityCurl)) = value;
		}
	}

	// Token: 0x1700070E RID: 1806
	// (get) Token: 0x06002781 RID: 10113 RVA: 0x000DE010 File Offset: 0x000DC210
	// (set) Token: 0x06002782 RID: 10114 RVA: 0x000DE038 File Offset: 0x000DC238
	public unsafe bool ParticleRaysOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRaysOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRaysOn)) = value;
		}
	}

	// Token: 0x1700070F RID: 1807
	// (get) Token: 0x06002783 RID: 10115 RVA: 0x000DE05C File Offset: 0x000DC25C
	// (set) Token: 0x06002784 RID: 10116 RVA: 0x000DE084 File Offset: 0x000DC284
	public unsafe float ParticleRayLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRayLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRayLength)) = value;
		}
	}

	// Token: 0x17000710 RID: 1808
	// (get) Token: 0x06002785 RID: 10117 RVA: 0x000DE0A8 File Offset: 0x000DC2A8
	// (set) Token: 0x06002786 RID: 10118 RVA: 0x000DE0D0 File Offset: 0x000DC2D0
	public unsafe float ParticleRayOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRayOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRayOpacity)) = value;
		}
	}

	// Token: 0x17000711 RID: 1809
	// (get) Token: 0x06002787 RID: 10119 RVA: 0x000DE0F4 File Offset: 0x000DC2F4
	// (set) Token: 0x06002788 RID: 10120 RVA: 0x000DE11C File Offset: 0x000DC31C
	public unsafe float ParticleRayAngle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRayAngle);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRayAngle)) = value;
		}
	}

	// Token: 0x17000712 RID: 1810
	// (get) Token: 0x06002789 RID: 10121 RVA: 0x000DE140 File Offset: 0x000DC340
	// (set) Token: 0x0600278A RID: 10122 RVA: 0x000DE168 File Offset: 0x000DC368
	public unsafe float ParticleRaySpread
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRaySpread);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleRaySpread)) = value;
		}
	}

	// Token: 0x17000713 RID: 1811
	// (get) Token: 0x0600278B RID: 10123 RVA: 0x000DE18C File Offset: 0x000DC38C
	// (set) Token: 0x0600278C RID: 10124 RVA: 0x000DE1B4 File Offset: 0x000DC3B4
	public unsafe float ParticleAlphaFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleAlphaFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleAlphaFactor)) = value;
		}
	}

	// Token: 0x17000714 RID: 1812
	// (get) Token: 0x0600278D RID: 10125 RVA: 0x000DE1D8 File Offset: 0x000DC3D8
	// (set) Token: 0x0600278E RID: 10126 RVA: 0x000DE200 File Offset: 0x000DC400
	public unsafe float ParticleAdditiveFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleAdditiveFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleAdditiveFactor)) = value;
		}
	}

	// Token: 0x17000715 RID: 1813
	// (get) Token: 0x0600278F RID: 10127 RVA: 0x000DE224 File Offset: 0x000DC424
	// (set) Token: 0x06002790 RID: 10128 RVA: 0x000DE24C File Offset: 0x000DC44C
	public unsafe float FireOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_FireOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_FireOpacity)) = value;
		}
	}

	// Token: 0x17000716 RID: 1814
	// (get) Token: 0x06002791 RID: 10129 RVA: 0x000DE270 File Offset: 0x000DC470
	// (set) Token: 0x06002792 RID: 10130 RVA: 0x000DE298 File Offset: 0x000DC498
	public unsafe float FireScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_FireScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_FireScale)) = value;
		}
	}

	// Token: 0x17000717 RID: 1815
	// (get) Token: 0x06002793 RID: 10131 RVA: 0x000DE2BC File Offset: 0x000DC4BC
	// (set) Token: 0x06002794 RID: 10132 RVA: 0x000DE2E4 File Offset: 0x000DC4E4
	public unsafe float SmokeOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SmokeOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SmokeOpacity)) = value;
		}
	}

	// Token: 0x17000718 RID: 1816
	// (get) Token: 0x06002795 RID: 10133 RVA: 0x000DE308 File Offset: 0x000DC508
	// (set) Token: 0x06002796 RID: 10134 RVA: 0x000DE330 File Offset: 0x000DC530
	public unsafe float StreakletLifetime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletLifetime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletLifetime)) = value;
		}
	}

	// Token: 0x17000719 RID: 1817
	// (get) Token: 0x06002797 RID: 10135 RVA: 0x000DE354 File Offset: 0x000DC554
	// (set) Token: 0x06002798 RID: 10136 RVA: 0x000DE37C File Offset: 0x000DC57C
	public unsafe float StreakletWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletWidth)) = value;
		}
	}

	// Token: 0x1700071A RID: 1818
	// (get) Token: 0x06002799 RID: 10137 RVA: 0x000DE3A0 File Offset: 0x000DC5A0
	// (set) Token: 0x0600279A RID: 10138 RVA: 0x000DE3C8 File Offset: 0x000DC5C8
	public unsafe float StreakletOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletOpacity)) = value;
		}
	}

	// Token: 0x1700071B RID: 1819
	// (get) Token: 0x0600279B RID: 10139 RVA: 0x000DE3EC File Offset: 0x000DC5EC
	// (set) Token: 0x0600279C RID: 10140 RVA: 0x000DE414 File Offset: 0x000DC614
	public unsafe float StreakletSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_StreakletSpeed)) = value;
		}
	}

	// Token: 0x1700071C RID: 1820
	// (get) Token: 0x0600279D RID: 10141 RVA: 0x000DE438 File Offset: 0x000DC638
	// (set) Token: 0x0600279E RID: 10142 RVA: 0x000DE461 File Offset: 0x000DC661
	public unsafe string SaberType
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberType);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberType), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700071D RID: 1821
	// (get) Token: 0x0600279F RID: 10143 RVA: 0x000DE488 File Offset: 0x000DC688
	// (set) Token: 0x060027A0 RID: 10144 RVA: 0x000DE4B0 File Offset: 0x000DC6B0
	public unsafe float SaberBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberBrightness)) = value;
		}
	}

	// Token: 0x1700071E RID: 1822
	// (get) Token: 0x060027A1 RID: 10145 RVA: 0x000DE4D4 File Offset: 0x000DC6D4
	// (set) Token: 0x060027A2 RID: 10146 RVA: 0x000DE4FC File Offset: 0x000DC6FC
	public unsafe float SaberBrightnessColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberBrightnessColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberBrightnessColor)) = value;
		}
	}

	// Token: 0x1700071F RID: 1823
	// (get) Token: 0x060027A3 RID: 10147 RVA: 0x000DE520 File Offset: 0x000DC720
	// (set) Token: 0x060027A4 RID: 10148 RVA: 0x000DE548 File Offset: 0x000DC748
	public unsafe float SaberOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberOpacity)) = value;
		}
	}

	// Token: 0x17000720 RID: 1824
	// (get) Token: 0x060027A5 RID: 10149 RVA: 0x000DE56C File Offset: 0x000DC76C
	// (set) Token: 0x060027A6 RID: 10150 RVA: 0x000DE594 File Offset: 0x000DC794
	public unsafe float SaberSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberSpeed)) = value;
		}
	}

	// Token: 0x17000721 RID: 1825
	// (get) Token: 0x060027A7 RID: 10151 RVA: 0x000DE5B8 File Offset: 0x000DC7B8
	// (set) Token: 0x060027A8 RID: 10152 RVA: 0x000DE5E0 File Offset: 0x000DC7E0
	public unsafe float SaberThreshold
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberThreshold);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberThreshold)) = value;
		}
	}

	// Token: 0x17000722 RID: 1826
	// (get) Token: 0x060027A9 RID: 10153 RVA: 0x000DE604 File Offset: 0x000DC804
	// (set) Token: 0x060027AA RID: 10154 RVA: 0x000DE62C File Offset: 0x000DC82C
	public unsafe float SaberSoftness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberSoftness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberSoftness)) = value;
		}
	}

	// Token: 0x17000723 RID: 1827
	// (get) Token: 0x060027AB RID: 10155 RVA: 0x000DE650 File Offset: 0x000DC850
	// (set) Token: 0x060027AC RID: 10156 RVA: 0x000DE678 File Offset: 0x000DC878
	public unsafe float SaberBlendFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberBlendFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberBlendFactor)) = value;
		}
	}

	// Token: 0x17000724 RID: 1828
	// (get) Token: 0x060027AD RID: 10157 RVA: 0x000DE69C File Offset: 0x000DC89C
	// (set) Token: 0x060027AE RID: 10158 RVA: 0x000DE6C4 File Offset: 0x000DC8C4
	public unsafe float SaberCoreWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberCoreWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberCoreWidth)) = value;
		}
	}

	// Token: 0x17000725 RID: 1829
	// (get) Token: 0x060027AF RID: 10159 RVA: 0x000DE6E8 File Offset: 0x000DC8E8
	// (set) Token: 0x060027B0 RID: 10160 RVA: 0x000DE710 File Offset: 0x000DC910
	public unsafe float SaberCoreOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberCoreOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberCoreOpacity)) = value;
		}
	}

	// Token: 0x17000726 RID: 1830
	// (get) Token: 0x060027B1 RID: 10161 RVA: 0x000DE734 File Offset: 0x000DC934
	// (set) Token: 0x060027B2 RID: 10162 RVA: 0x000DE75C File Offset: 0x000DC95C
	public unsafe float SaberWindSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberWindSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberWindSpeed)) = value;
		}
	}

	// Token: 0x17000727 RID: 1831
	// (get) Token: 0x060027B3 RID: 10163 RVA: 0x000DE780 File Offset: 0x000DC980
	// (set) Token: 0x060027B4 RID: 10164 RVA: 0x000DE7A8 File Offset: 0x000DC9A8
	public unsafe float SaberEvolutionSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberEvolutionSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberEvolutionSpeed)) = value;
		}
	}

	// Token: 0x17000728 RID: 1832
	// (get) Token: 0x060027B5 RID: 10165 RVA: 0x000DE7CC File Offset: 0x000DC9CC
	// (set) Token: 0x060027B6 RID: 10166 RVA: 0x000DE7F4 File Offset: 0x000DC9F4
	public unsafe float SaberDistortion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberDistortion);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberDistortion)) = value;
		}
	}

	// Token: 0x17000729 RID: 1833
	// (get) Token: 0x060027B7 RID: 10167 RVA: 0x000DE818 File Offset: 0x000DCA18
	// (set) Token: 0x060027B8 RID: 10168 RVA: 0x000DE840 File Offset: 0x000DCA40
	public unsafe float SaberDistortionFrequency
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberDistortionFrequency);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberDistortionFrequency)) = value;
		}
	}

	// Token: 0x1700072A RID: 1834
	// (get) Token: 0x060027B9 RID: 10169 RVA: 0x000DE864 File Offset: 0x000DCA64
	// (set) Token: 0x060027BA RID: 10170 RVA: 0x000DE88C File Offset: 0x000DCA8C
	public unsafe float SaberStaticDistortion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticDistortion);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticDistortion)) = value;
		}
	}

	// Token: 0x1700072B RID: 1835
	// (get) Token: 0x060027BB RID: 10171 RVA: 0x000DE8B0 File Offset: 0x000DCAB0
	// (set) Token: 0x060027BC RID: 10172 RVA: 0x000DE8D8 File Offset: 0x000DCAD8
	public unsafe float SaberStaticFrequency
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticFrequency);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticFrequency)) = value;
		}
	}

	// Token: 0x1700072C RID: 1836
	// (get) Token: 0x060027BD RID: 10173 RVA: 0x000DE8FC File Offset: 0x000DCAFC
	// (set) Token: 0x060027BE RID: 10174 RVA: 0x000DE924 File Offset: 0x000DCB24
	public unsafe float SaberStaticHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticHeight)) = value;
		}
	}

	// Token: 0x1700072D RID: 1837
	// (get) Token: 0x060027BF RID: 10175 RVA: 0x000DE948 File Offset: 0x000DCB48
	// (set) Token: 0x060027C0 RID: 10176 RVA: 0x000DE970 File Offset: 0x000DCB70
	public unsafe float SaberStaticOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberStaticOpacity)) = value;
		}
	}

	// Token: 0x1700072E RID: 1838
	// (get) Token: 0x060027C1 RID: 10177 RVA: 0x000DE994 File Offset: 0x000DCB94
	// (set) Token: 0x060027C2 RID: 10178 RVA: 0x000DE9BD File Offset: 0x000DCBBD
	public unsafe string MIDIFile
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIFile);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIFile), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700072F RID: 1839
	// (get) Token: 0x060027C3 RID: 10179 RVA: 0x000DE9E4 File Offset: 0x000DCBE4
	// (set) Token: 0x060027C4 RID: 10180 RVA: 0x000DEA0D File Offset: 0x000DCC0D
	public unsafe string AudioFile
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioFile);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioFile), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000730 RID: 1840
	// (get) Token: 0x060027C5 RID: 10181 RVA: 0x000DEA34 File Offset: 0x000DCC34
	// (set) Token: 0x060027C6 RID: 10182 RVA: 0x000DEA5D File Offset: 0x000DCC5D
	public unsafe string VideoFile
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoFile);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoFile), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000731 RID: 1841
	// (get) Token: 0x060027C7 RID: 10183 RVA: 0x000DEA84 File Offset: 0x000DCC84
	// (set) Token: 0x060027C8 RID: 10184 RVA: 0x000DEAAC File Offset: 0x000DCCAC
	public unsafe float VideoLoadRequest
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoLoadRequest);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoLoadRequest)) = value;
		}
	}

	// Token: 0x17000732 RID: 1842
	// (get) Token: 0x060027C9 RID: 10185 RVA: 0x000DEAD0 File Offset: 0x000DCCD0
	// (set) Token: 0x060027CA RID: 10186 RVA: 0x000DEAF8 File Offset: 0x000DCCF8
	public unsafe int SaberLoadRequest
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberLoadRequest);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberLoadRequest)) = value;
		}
	}

	// Token: 0x17000733 RID: 1843
	// (get) Token: 0x060027CB RID: 10187 RVA: 0x000DEB1C File Offset: 0x000DCD1C
	// (set) Token: 0x060027CC RID: 10188 RVA: 0x000DEB44 File Offset: 0x000DCD44
	public unsafe int TextureLoadRequest
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLoadRequest);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLoadRequest)) = value;
		}
	}

	// Token: 0x17000734 RID: 1844
	// (get) Token: 0x060027CD RID: 10189 RVA: 0x000DEB68 File Offset: 0x000DCD68
	// (set) Token: 0x060027CE RID: 10190 RVA: 0x000DEB90 File Offset: 0x000DCD90
	public unsafe float BackgroundLoadRequest
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundLoadRequest);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundLoadRequest)) = value;
		}
	}

	// Token: 0x17000735 RID: 1845
	// (get) Token: 0x060027CF RID: 10191 RVA: 0x000DEBB4 File Offset: 0x000DCDB4
	// (set) Token: 0x060027D0 RID: 10192 RVA: 0x000DEBDC File Offset: 0x000DCDDC
	public unsafe bool LoadVideoUnity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadVideoUnity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadVideoUnity)) = value;
		}
	}

	// Token: 0x17000736 RID: 1846
	// (get) Token: 0x060027D1 RID: 10193 RVA: 0x000DEC00 File Offset: 0x000DCE00
	// (set) Token: 0x060027D2 RID: 10194 RVA: 0x000DEC28 File Offset: 0x000DCE28
	public unsafe bool LoadSaberUnity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadSaberUnity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadSaberUnity)) = value;
		}
	}

	// Token: 0x17000737 RID: 1847
	// (get) Token: 0x060027D3 RID: 10195 RVA: 0x000DEC4C File Offset: 0x000DCE4C
	// (set) Token: 0x060027D4 RID: 10196 RVA: 0x000DEC74 File Offset: 0x000DCE74
	public unsafe bool LoadTextureUnity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadTextureUnity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadTextureUnity)) = value;
		}
	}

	// Token: 0x17000738 RID: 1848
	// (get) Token: 0x060027D5 RID: 10197 RVA: 0x000DEC98 File Offset: 0x000DCE98
	// (set) Token: 0x060027D6 RID: 10198 RVA: 0x000DECC0 File Offset: 0x000DCEC0
	public unsafe bool LoadBackgroundUnity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadBackgroundUnity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadBackgroundUnity)) = value;
		}
	}

	// Token: 0x17000739 RID: 1849
	// (get) Token: 0x060027D7 RID: 10199 RVA: 0x000DECE4 File Offset: 0x000DCEE4
	// (set) Token: 0x060027D8 RID: 10200 RVA: 0x000DED0D File Offset: 0x000DCF0D
	public unsafe string NoteTextureFile
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureFile);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureFile), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700073A RID: 1850
	// (get) Token: 0x060027D9 RID: 10201 RVA: 0x000DED34 File Offset: 0x000DCF34
	// (set) Token: 0x060027DA RID: 10202 RVA: 0x000DED5D File Offset: 0x000DCF5D
	public unsafe string BackgroundFile
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundFile);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundFile), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700073B RID: 1851
	// (get) Token: 0x060027DB RID: 10203 RVA: 0x000DED84 File Offset: 0x000DCF84
	// (set) Token: 0x060027DC RID: 10204 RVA: 0x000DEDAC File Offset: 0x000DCFAC
	public unsafe bool TempoOverrideOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TempoOverrideOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TempoOverrideOn)) = value;
		}
	}

	// Token: 0x1700073C RID: 1852
	// (get) Token: 0x060027DD RID: 10205 RVA: 0x000DEDD0 File Offset: 0x000DCFD0
	// (set) Token: 0x060027DE RID: 10206 RVA: 0x000DEDF8 File Offset: 0x000DCFF8
	public unsafe float TempoBPM
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TempoBPM);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TempoBPM)) = value;
		}
	}

	// Token: 0x1700073D RID: 1853
	// (get) Token: 0x060027DF RID: 10207 RVA: 0x000DEE1C File Offset: 0x000DD01C
	// (set) Token: 0x060027E0 RID: 10208 RVA: 0x000DEE44 File Offset: 0x000DD044
	public unsafe float CameraOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraOpacity)) = value;
		}
	}

	// Token: 0x1700073E RID: 1854
	// (get) Token: 0x060027E1 RID: 10209 RVA: 0x000DEE68 File Offset: 0x000DD068
	// (set) Token: 0x060027E2 RID: 10210 RVA: 0x000DEE90 File Offset: 0x000DD090
	public unsafe float CameraScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraScale)) = value;
		}
	}

	// Token: 0x1700073F RID: 1855
	// (get) Token: 0x060027E3 RID: 10211 RVA: 0x000DEEB4 File Offset: 0x000DD0B4
	// (set) Token: 0x060027E4 RID: 10212 RVA: 0x000DEEDC File Offset: 0x000DD0DC
	public unsafe float CameraRotation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraRotation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraRotation)) = value;
		}
	}

	// Token: 0x17000740 RID: 1856
	// (get) Token: 0x060027E5 RID: 10213 RVA: 0x000DEF00 File Offset: 0x000DD100
	// (set) Token: 0x060027E6 RID: 10214 RVA: 0x000DEF28 File Offset: 0x000DD128
	public unsafe float CameraDistortion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraDistortion);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraDistortion)) = value;
		}
	}

	// Token: 0x17000741 RID: 1857
	// (get) Token: 0x060027E7 RID: 10215 RVA: 0x000DEF4C File Offset: 0x000DD14C
	// (set) Token: 0x060027E8 RID: 10216 RVA: 0x000DEF74 File Offset: 0x000DD174
	public unsafe float CameraCropTop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropTop);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropTop)) = value;
		}
	}

	// Token: 0x17000742 RID: 1858
	// (get) Token: 0x060027E9 RID: 10217 RVA: 0x000DEF98 File Offset: 0x000DD198
	// (set) Token: 0x060027EA RID: 10218 RVA: 0x000DEFC0 File Offset: 0x000DD1C0
	public unsafe float CameraCropBottom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropBottom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropBottom)) = value;
		}
	}

	// Token: 0x17000743 RID: 1859
	// (get) Token: 0x060027EB RID: 10219 RVA: 0x000DEFE4 File Offset: 0x000DD1E4
	// (set) Token: 0x060027EC RID: 10220 RVA: 0x000DF00C File Offset: 0x000DD20C
	public unsafe float CameraCropLeft
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropLeft);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropLeft)) = value;
		}
	}

	// Token: 0x17000744 RID: 1860
	// (get) Token: 0x060027ED RID: 10221 RVA: 0x000DF030 File Offset: 0x000DD230
	// (set) Token: 0x060027EE RID: 10222 RVA: 0x000DF058 File Offset: 0x000DD258
	public unsafe float CameraCropRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraCropRight)) = value;
		}
	}

	// Token: 0x17000745 RID: 1861
	// (get) Token: 0x060027EF RID: 10223 RVA: 0x000DF07C File Offset: 0x000DD27C
	// (set) Token: 0x060027F0 RID: 10224 RVA: 0x000DF0A4 File Offset: 0x000DD2A4
	public unsafe float CameraPositionTopBottom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraPositionTopBottom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraPositionTopBottom)) = value;
		}
	}

	// Token: 0x17000746 RID: 1862
	// (get) Token: 0x060027F1 RID: 10225 RVA: 0x000DF0C8 File Offset: 0x000DD2C8
	// (set) Token: 0x060027F2 RID: 10226 RVA: 0x000DF0F0 File Offset: 0x000DD2F0
	public unsafe float CameraPositionLeftRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraPositionLeftRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraPositionLeftRight)) = value;
		}
	}

	// Token: 0x17000747 RID: 1863
	// (get) Token: 0x060027F3 RID: 10227 RVA: 0x000DF114 File Offset: 0x000DD314
	// (set) Token: 0x060027F4 RID: 10228 RVA: 0x000DF13C File Offset: 0x000DD33C
	public unsafe float CameraBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraBrightness)) = value;
		}
	}

	// Token: 0x17000748 RID: 1864
	// (get) Token: 0x060027F5 RID: 10229 RVA: 0x000DF160 File Offset: 0x000DD360
	// (set) Token: 0x060027F6 RID: 10230 RVA: 0x000DF188 File Offset: 0x000DD388
	public unsafe float CameraContrast
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraContrast);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraContrast)) = value;
		}
	}

	// Token: 0x17000749 RID: 1865
	// (get) Token: 0x060027F7 RID: 10231 RVA: 0x000DF1AC File Offset: 0x000DD3AC
	// (set) Token: 0x060027F8 RID: 10232 RVA: 0x000DF1D4 File Offset: 0x000DD3D4
	public unsafe float CameraHue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraHue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraHue)) = value;
		}
	}

	// Token: 0x1700074A RID: 1866
	// (get) Token: 0x060027F9 RID: 10233 RVA: 0x000DF1F8 File Offset: 0x000DD3F8
	// (set) Token: 0x060027FA RID: 10234 RVA: 0x000DF220 File Offset: 0x000DD420
	public unsafe float CameraSaturation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraSaturation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraSaturation)) = value;
		}
	}

	// Token: 0x1700074B RID: 1867
	// (get) Token: 0x060027FB RID: 10235 RVA: 0x000DF244 File Offset: 0x000DD444
	// (set) Token: 0x060027FC RID: 10236 RVA: 0x000DF26C File Offset: 0x000DD46C
	public unsafe float CameraExposureBias
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraExposureBias);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraExposureBias)) = value;
		}
	}

	// Token: 0x1700074C RID: 1868
	// (get) Token: 0x060027FD RID: 10237 RVA: 0x000DF290 File Offset: 0x000DD490
	// (set) Token: 0x060027FE RID: 10238 RVA: 0x000DF2B9 File Offset: 0x000DD4B9
	public unsafe string CameraExposureMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraExposureMode);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraExposureMode), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700074D RID: 1869
	// (get) Token: 0x060027FF RID: 10239 RVA: 0x000DF2E0 File Offset: 0x000DD4E0
	// (set) Token: 0x06002800 RID: 10240 RVA: 0x000DF308 File Offset: 0x000DD508
	public unsafe float CameraZoom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraZoom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraZoom)) = value;
		}
	}

	// Token: 0x1700074E RID: 1870
	// (get) Token: 0x06002801 RID: 10241 RVA: 0x000DF32C File Offset: 0x000DD52C
	// (set) Token: 0x06002802 RID: 10242 RVA: 0x000DF355 File Offset: 0x000DD555
	public unsafe string CameraOrder
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraOrder);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraOrder), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700074F RID: 1871
	// (get) Token: 0x06002803 RID: 10243 RVA: 0x000DF37C File Offset: 0x000DD57C
	// (set) Token: 0x06002804 RID: 10244 RVA: 0x000DF3A5 File Offset: 0x000DD5A5
	public unsafe string CameraFramework
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraFramework);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraFramework), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000750 RID: 1872
	// (get) Token: 0x06002805 RID: 10245 RVA: 0x000DF3CC File Offset: 0x000DD5CC
	// (set) Token: 0x06002806 RID: 10246 RVA: 0x000DF3F5 File Offset: 0x000DD5F5
	public unsafe string CameraResolution
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraResolution);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraResolution), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000751 RID: 1873
	// (get) Token: 0x06002807 RID: 10247 RVA: 0x000DF41C File Offset: 0x000DD61C
	// (set) Token: 0x06002808 RID: 10248 RVA: 0x000DF444 File Offset: 0x000DD644
	public unsafe int CameraFramerate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraFramerate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraFramerate)) = value;
		}
	}

	// Token: 0x17000752 RID: 1874
	// (get) Token: 0x06002809 RID: 10249 RVA: 0x000DF468 File Offset: 0x000DD668
	// (set) Token: 0x0600280A RID: 10250 RVA: 0x000DF490 File Offset: 0x000DD690
	public unsafe bool Keyboard3DOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Keyboard3DOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Keyboard3DOn)) = value;
		}
	}

	// Token: 0x17000753 RID: 1875
	// (get) Token: 0x0600280B RID: 10251 RVA: 0x000DF4B4 File Offset: 0x000DD6B4
	// (set) Token: 0x0600280C RID: 10252 RVA: 0x000DF4DC File Offset: 0x000DD6DC
	public unsafe float videoAudioRenderTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoAudioRenderTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoAudioRenderTimeOffset)) = value;
		}
	}

	// Token: 0x17000754 RID: 1876
	// (get) Token: 0x0600280D RID: 10253 RVA: 0x000DF500 File Offset: 0x000DD700
	// (set) Token: 0x0600280E RID: 10254 RVA: 0x000DF528 File Offset: 0x000DD728
	public unsafe float SyncWindowLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SyncWindowLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SyncWindowLength)) = value;
		}
	}

	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x0600280F RID: 10255 RVA: 0x000DF54C File Offset: 0x000DD74C
	// (set) Token: 0x06002810 RID: 10256 RVA: 0x000DF574 File Offset: 0x000DD774
	public unsafe float AutoSyncThreshold
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AutoSyncThreshold);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AutoSyncThreshold)) = value;
		}
	}

	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x06002811 RID: 10257 RVA: 0x000DF598 File Offset: 0x000DD798
	// (set) Token: 0x06002812 RID: 10258 RVA: 0x000DF5C0 File Offset: 0x000DD7C0
	public unsafe bool SyncerOpen
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SyncerOpen);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SyncerOpen)) = value;
		}
	}

	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x06002813 RID: 10259 RVA: 0x000DF5E4 File Offset: 0x000DD7E4
	// (set) Token: 0x06002814 RID: 10260 RVA: 0x000DF618 File Offset: 0x000DD818
	public unsafe AudioClip VideoWaveformClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoWaveformClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoWaveformClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x06002815 RID: 10261 RVA: 0x000DF640 File Offset: 0x000DD840
	// (set) Token: 0x06002816 RID: 10262 RVA: 0x000DF674 File Offset: 0x000DD874
	public unsafe Il2CppStructArray<float> VideoWaveformSamples
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoWaveformSamples);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoWaveformSamples), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000759 RID: 1881
	// (get) Token: 0x06002817 RID: 10263 RVA: 0x000DF69C File Offset: 0x000DD89C
	// (set) Token: 0x06002818 RID: 10264 RVA: 0x000DF6D0 File Offset: 0x000DD8D0
	public unsafe Il2CppStructArray<float> AudioWaveformSamples
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioWaveformSamples);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioWaveformSamples), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700075A RID: 1882
	// (get) Token: 0x06002819 RID: 10265 RVA: 0x000DF6F8 File Offset: 0x000DD8F8
	// (set) Token: 0x0600281A RID: 10266 RVA: 0x000DF720 File Offset: 0x000DD920
	public unsafe bool VideoSoundOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoSoundOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoSoundOn)) = value;
		}
	}

	// Token: 0x1700075B RID: 1883
	// (get) Token: 0x0600281B RID: 10267 RVA: 0x000DF744 File Offset: 0x000DD944
	// (set) Token: 0x0600281C RID: 10268 RVA: 0x000DF76C File Offset: 0x000DD96C
	public unsafe float VideoOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoOpacity)) = value;
		}
	}

	// Token: 0x1700075C RID: 1884
	// (get) Token: 0x0600281D RID: 10269 RVA: 0x000DF790 File Offset: 0x000DD990
	// (set) Token: 0x0600281E RID: 10270 RVA: 0x000DF7B8 File Offset: 0x000DD9B8
	public unsafe float VideoScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoScale)) = value;
		}
	}

	// Token: 0x1700075D RID: 1885
	// (get) Token: 0x0600281F RID: 10271 RVA: 0x000DF7DC File Offset: 0x000DD9DC
	// (set) Token: 0x06002820 RID: 10272 RVA: 0x000DF804 File Offset: 0x000DDA04
	public unsafe float VideoRotation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoRotation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoRotation)) = value;
		}
	}

	// Token: 0x1700075E RID: 1886
	// (get) Token: 0x06002821 RID: 10273 RVA: 0x000DF828 File Offset: 0x000DDA28
	// (set) Token: 0x06002822 RID: 10274 RVA: 0x000DF850 File Offset: 0x000DDA50
	public unsafe float VideoDistortion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoDistortion);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoDistortion)) = value;
		}
	}

	// Token: 0x1700075F RID: 1887
	// (get) Token: 0x06002823 RID: 10275 RVA: 0x000DF874 File Offset: 0x000DDA74
	// (set) Token: 0x06002824 RID: 10276 RVA: 0x000DF89C File Offset: 0x000DDA9C
	public unsafe float VideoCropTop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropTop);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropTop)) = value;
		}
	}

	// Token: 0x17000760 RID: 1888
	// (get) Token: 0x06002825 RID: 10277 RVA: 0x000DF8C0 File Offset: 0x000DDAC0
	// (set) Token: 0x06002826 RID: 10278 RVA: 0x000DF8E8 File Offset: 0x000DDAE8
	public unsafe float VideoCropBottom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropBottom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropBottom)) = value;
		}
	}

	// Token: 0x17000761 RID: 1889
	// (get) Token: 0x06002827 RID: 10279 RVA: 0x000DF90C File Offset: 0x000DDB0C
	// (set) Token: 0x06002828 RID: 10280 RVA: 0x000DF934 File Offset: 0x000DDB34
	public unsafe float VideoCropLeft
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropLeft);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropLeft)) = value;
		}
	}

	// Token: 0x17000762 RID: 1890
	// (get) Token: 0x06002829 RID: 10281 RVA: 0x000DF958 File Offset: 0x000DDB58
	// (set) Token: 0x0600282A RID: 10282 RVA: 0x000DF980 File Offset: 0x000DDB80
	public unsafe float VideoCropRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCropRight)) = value;
		}
	}

	// Token: 0x17000763 RID: 1891
	// (get) Token: 0x0600282B RID: 10283 RVA: 0x000DF9A4 File Offset: 0x000DDBA4
	// (set) Token: 0x0600282C RID: 10284 RVA: 0x000DF9CC File Offset: 0x000DDBCC
	public unsafe float VideoBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoBrightness)) = value;
		}
	}

	// Token: 0x17000764 RID: 1892
	// (get) Token: 0x0600282D RID: 10285 RVA: 0x000DF9F0 File Offset: 0x000DDBF0
	// (set) Token: 0x0600282E RID: 10286 RVA: 0x000DFA18 File Offset: 0x000DDC18
	public unsafe float VideoContrast
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoContrast);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoContrast)) = value;
		}
	}

	// Token: 0x17000765 RID: 1893
	// (get) Token: 0x0600282F RID: 10287 RVA: 0x000DFA3C File Offset: 0x000DDC3C
	// (set) Token: 0x06002830 RID: 10288 RVA: 0x000DFA64 File Offset: 0x000DDC64
	public unsafe float VideoHue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoHue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoHue)) = value;
		}
	}

	// Token: 0x17000766 RID: 1894
	// (get) Token: 0x06002831 RID: 10289 RVA: 0x000DFA88 File Offset: 0x000DDC88
	// (set) Token: 0x06002832 RID: 10290 RVA: 0x000DFAB0 File Offset: 0x000DDCB0
	public unsafe float VideoSaturation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoSaturation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoSaturation)) = value;
		}
	}

	// Token: 0x17000767 RID: 1895
	// (get) Token: 0x06002833 RID: 10291 RVA: 0x000DFAD4 File Offset: 0x000DDCD4
	// (set) Token: 0x06002834 RID: 10292 RVA: 0x000DFAFC File Offset: 0x000DDCFC
	public unsafe bool VideoTransformBoxOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoTransformBoxOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoTransformBoxOn)) = value;
		}
	}

	// Token: 0x17000768 RID: 1896
	// (get) Token: 0x06002835 RID: 10293 RVA: 0x000DFB20 File Offset: 0x000DDD20
	// (set) Token: 0x06002836 RID: 10294 RVA: 0x000DFB48 File Offset: 0x000DDD48
	public unsafe bool AlignGuideOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AlignGuideOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AlignGuideOn)) = value;
		}
	}

	// Token: 0x17000769 RID: 1897
	// (get) Token: 0x06002837 RID: 10295 RVA: 0x000DFB6C File Offset: 0x000DDD6C
	// (set) Token: 0x06002838 RID: 10296 RVA: 0x000DFB94 File Offset: 0x000DDD94
	public unsafe float VideoPositionTopBottom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoPositionTopBottom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoPositionTopBottom)) = value;
		}
	}

	// Token: 0x1700076A RID: 1898
	// (get) Token: 0x06002839 RID: 10297 RVA: 0x000DFBB8 File Offset: 0x000DDDB8
	// (set) Token: 0x0600283A RID: 10298 RVA: 0x000DFBE0 File Offset: 0x000DDDE0
	public unsafe float VideoPositionLeftRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoPositionLeftRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoPositionLeftRight)) = value;
		}
	}

	// Token: 0x1700076B RID: 1899
	// (get) Token: 0x0600283B RID: 10299 RVA: 0x000DFC04 File Offset: 0x000DDE04
	// (set) Token: 0x0600283C RID: 10300 RVA: 0x000DFC2C File Offset: 0x000DDE2C
	public unsafe float videoTimeSmallOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoTimeSmallOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoTimeSmallOffset)) = value;
		}
	}

	// Token: 0x1700076C RID: 1900
	// (get) Token: 0x0600283D RID: 10301 RVA: 0x000DFC50 File Offset: 0x000DDE50
	// (set) Token: 0x0600283E RID: 10302 RVA: 0x000DFC78 File Offset: 0x000DDE78
	public unsafe float videoTimeLargeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoTimeLargeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoTimeLargeOffset)) = value;
		}
	}

	// Token: 0x1700076D RID: 1901
	// (get) Token: 0x0600283F RID: 10303 RVA: 0x000DFC9C File Offset: 0x000DDE9C
	// (set) Token: 0x06002840 RID: 10304 RVA: 0x000DFCC4 File Offset: 0x000DDEC4
	public unsafe float VideoTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoTimeOffset)) = value;
		}
	}

	// Token: 0x1700076E RID: 1902
	// (get) Token: 0x06002841 RID: 10305 RVA: 0x000DFCE8 File Offset: 0x000DDEE8
	// (set) Token: 0x06002842 RID: 10306 RVA: 0x000DFD10 File Offset: 0x000DDF10
	public unsafe float audioTimeSmallOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_audioTimeSmallOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_audioTimeSmallOffset)) = value;
		}
	}

	// Token: 0x1700076F RID: 1903
	// (get) Token: 0x06002843 RID: 10307 RVA: 0x000DFD34 File Offset: 0x000DDF34
	// (set) Token: 0x06002844 RID: 10308 RVA: 0x000DFD5C File Offset: 0x000DDF5C
	public unsafe float audioTimeLargeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_audioTimeLargeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_audioTimeLargeOffset)) = value;
		}
	}

	// Token: 0x17000770 RID: 1904
	// (get) Token: 0x06002845 RID: 10309 RVA: 0x000DFD80 File Offset: 0x000DDF80
	// (set) Token: 0x06002846 RID: 10310 RVA: 0x000DFDA8 File Offset: 0x000DDFA8
	public unsafe float AudioTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioTimeOffset)) = value;
		}
	}

	// Token: 0x17000771 RID: 1905
	// (get) Token: 0x06002847 RID: 10311 RVA: 0x000DFDCC File Offset: 0x000DDFCC
	// (set) Token: 0x06002848 RID: 10312 RVA: 0x000DFDF4 File Offset: 0x000DDFF4
	public unsafe float MIDIReverbTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIReverbTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIReverbTime)) = value;
		}
	}

	// Token: 0x17000772 RID: 1906
	// (get) Token: 0x06002849 RID: 10313 RVA: 0x000DFE18 File Offset: 0x000DE018
	// (set) Token: 0x0600284A RID: 10314 RVA: 0x000DFE40 File Offset: 0x000DE040
	public unsafe float MIDIReverbMix
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIReverbMix);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIReverbMix)) = value;
		}
	}

	// Token: 0x17000773 RID: 1907
	// (get) Token: 0x0600284B RID: 10315 RVA: 0x000DFE64 File Offset: 0x000DE064
	// (set) Token: 0x0600284C RID: 10316 RVA: 0x000DFE98 File Offset: 0x000DE098
	public unsafe List<ObjectPublicStDJDFStFBCoGGStInIIUnique> saveFilesList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_saveFilesList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicStDJDFStFBCoGGStInIIUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_saveFilesList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000774 RID: 1908
	// (get) Token: 0x0600284D RID: 10317 RVA: 0x000DFEC0 File Offset: 0x000DE0C0
	// (set) Token: 0x0600284E RID: 10318 RVA: 0x000DFEF4 File Offset: 0x000DE0F4
	public unsafe List<string> sampleSaveFiles
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sampleSaveFiles);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sampleSaveFiles), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000775 RID: 1909
	// (get) Token: 0x0600284F RID: 10319 RVA: 0x000DFF1C File Offset: 0x000DE11C
	// (set) Token: 0x06002850 RID: 10320 RVA: 0x000DFF50 File Offset: 0x000DE150
	public unsafe List<ObjectPublicStDJDFStFBCoGGStInIIUnique> pieceNamesList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_pieceNamesList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicStDJDFStFBCoGGStInIIUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_pieceNamesList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000776 RID: 1910
	// (get) Token: 0x06002851 RID: 10321 RVA: 0x000DFF78 File Offset: 0x000DE178
	// (set) Token: 0x06002852 RID: 10322 RVA: 0x000DFFAC File Offset: 0x000DE1AC
	public unsafe List<SeeMusicPiece> piecesList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_piecesList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SeeMusicPiece>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_piecesList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000777 RID: 1911
	// (get) Token: 0x06002853 RID: 10323 RVA: 0x000DFFD4 File Offset: 0x000DE1D4
	// (set) Token: 0x06002854 RID: 10324 RVA: 0x000DFFFC File Offset: 0x000DE1FC
	public unsafe int selectedSaveIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_selectedSaveIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_selectedSaveIndex)) = value;
		}
	}

	// Token: 0x17000778 RID: 1912
	// (get) Token: 0x06002855 RID: 10325 RVA: 0x000E0020 File Offset: 0x000DE220
	// (set) Token: 0x06002856 RID: 10326 RVA: 0x000E0048 File Offset: 0x000DE248
	public unsafe int selectedPieceIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_selectedPieceIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_selectedPieceIndex)) = value;
		}
	}

	// Token: 0x17000779 RID: 1913
	// (get) Token: 0x06002857 RID: 10327 RVA: 0x000E006C File Offset: 0x000DE26C
	// (set) Token: 0x06002858 RID: 10328 RVA: 0x000E0095 File Offset: 0x000DE295
	public unsafe string Title
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Title);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Title), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700077A RID: 1914
	// (get) Token: 0x06002859 RID: 10329 RVA: 0x000E00BC File Offset: 0x000DE2BC
	// (set) Token: 0x0600285A RID: 10330 RVA: 0x000E00E5 File Offset: 0x000DE2E5
	public unsafe string Composer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Composer);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Composer), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700077B RID: 1915
	// (get) Token: 0x0600285B RID: 10331 RVA: 0x000E010C File Offset: 0x000DE30C
	// (set) Token: 0x0600285C RID: 10332 RVA: 0x000E0134 File Offset: 0x000DE334
	public unsafe bool LoadSamplePieces
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadSamplePieces);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LoadSamplePieces)) = value;
		}
	}

	// Token: 0x1700077C RID: 1916
	// (get) Token: 0x0600285D RID: 10333 RVA: 0x000E0158 File Offset: 0x000DE358
	// (set) Token: 0x0600285E RID: 10334 RVA: 0x000E0180 File Offset: 0x000DE380
	public unsafe bool ShowWelcomeAtLaunch
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ShowWelcomeAtLaunch);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ShowWelcomeAtLaunch)) = value;
		}
	}

	// Token: 0x1700077D RID: 1917
	// (get) Token: 0x0600285F RID: 10335 RVA: 0x000E01A4 File Offset: 0x000DE3A4
	// (set) Token: 0x06002860 RID: 10336 RVA: 0x000E01CD File Offset: 0x000DE3CD
	public unsafe string AnimationDirection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AnimationDirection);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AnimationDirection), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700077E RID: 1918
	// (get) Token: 0x06002861 RID: 10337 RVA: 0x000E01F4 File Offset: 0x000DE3F4
	// (set) Token: 0x06002862 RID: 10338 RVA: 0x000E021C File Offset: 0x000DE41C
	public unsafe bool BackgroundOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundOn)) = value;
		}
	}

	// Token: 0x1700077F RID: 1919
	// (get) Token: 0x06002863 RID: 10339 RVA: 0x000E0240 File Offset: 0x000DE440
	// (set) Token: 0x06002864 RID: 10340 RVA: 0x000E0269 File Offset: 0x000DE469
	public unsafe string BackgroundType
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundType);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundType), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000780 RID: 1920
	// (get) Token: 0x06002865 RID: 10341 RVA: 0x000E0290 File Offset: 0x000DE490
	// (set) Token: 0x06002866 RID: 10342 RVA: 0x000E02B8 File Offset: 0x000DE4B8
	public unsafe bool BackgroundColorOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundColorOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundColorOn)) = value;
		}
	}

	// Token: 0x17000781 RID: 1921
	// (get) Token: 0x06002867 RID: 10343 RVA: 0x000E02DC File Offset: 0x000DE4DC
	// (set) Token: 0x06002868 RID: 10344 RVA: 0x000E0304 File Offset: 0x000DE504
	public unsafe bool BackgroundChangesColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundChangesColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundChangesColor)) = value;
		}
	}

	// Token: 0x17000782 RID: 1922
	// (get) Token: 0x06002869 RID: 10345 RVA: 0x000E0328 File Offset: 0x000DE528
	// (set) Token: 0x0600286A RID: 10346 RVA: 0x000E0350 File Offset: 0x000DE550
	public unsafe bool ClickCreatesNote
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ClickCreatesNote);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ClickCreatesNote)) = value;
		}
	}

	// Token: 0x17000783 RID: 1923
	// (get) Token: 0x0600286B RID: 10347 RVA: 0x000E0374 File Offset: 0x000DE574
	// (set) Token: 0x0600286C RID: 10348 RVA: 0x000E039C File Offset: 0x000DE59C
	public unsafe bool MIDIEditingOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIEditingOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIEditingOn)) = value;
		}
	}

	// Token: 0x17000784 RID: 1924
	// (get) Token: 0x0600286D RID: 10349 RVA: 0x000E03C0 File Offset: 0x000DE5C0
	// (set) Token: 0x0600286E RID: 10350 RVA: 0x000E03E8 File Offset: 0x000DE5E8
	public unsafe bool AddNotesOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AddNotesOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AddNotesOn)) = value;
		}
	}

	// Token: 0x17000785 RID: 1925
	// (get) Token: 0x0600286F RID: 10351 RVA: 0x000E040C File Offset: 0x000DE60C
	// (set) Token: 0x06002870 RID: 10352 RVA: 0x000E0435 File Offset: 0x000DE635
	public unsafe string ColorMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ColorMode);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ColorMode), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000786 RID: 1926
	// (get) Token: 0x06002871 RID: 10353 RVA: 0x000E045C File Offset: 0x000DE65C
	// (set) Token: 0x06002872 RID: 10354 RVA: 0x000E0485 File Offset: 0x000DE685
	public unsafe string NoteStyle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteStyle);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteStyle), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000787 RID: 1927
	// (get) Token: 0x06002873 RID: 10355 RVA: 0x000E04AC File Offset: 0x000DE6AC
	// (set) Token: 0x06002874 RID: 10356 RVA: 0x000E04D5 File Offset: 0x000DE6D5
	public unsafe string NoteDimensions
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteDimensions);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteDimensions), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000788 RID: 1928
	// (get) Token: 0x06002875 RID: 10357 RVA: 0x000E04FC File Offset: 0x000DE6FC
	// (set) Token: 0x06002876 RID: 10358 RVA: 0x000E0525 File Offset: 0x000DE725
	public unsafe string NoteShape3D
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteShape3D);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteShape3D), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000789 RID: 1929
	// (get) Token: 0x06002877 RID: 10359 RVA: 0x000E054C File Offset: 0x000DE74C
	// (set) Token: 0x06002878 RID: 10360 RVA: 0x000E0574 File Offset: 0x000DE774
	public unsafe float NoteSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteSize)) = value;
		}
	}

	// Token: 0x1700078A RID: 1930
	// (get) Token: 0x06002879 RID: 10361 RVA: 0x000E0598 File Offset: 0x000DE798
	// (set) Token: 0x0600287A RID: 10362 RVA: 0x000E05C0 File Offset: 0x000DE7C0
	public unsafe float NoteMinimumLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteMinimumLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteMinimumLength)) = value;
		}
	}

	// Token: 0x1700078B RID: 1931
	// (get) Token: 0x0600287B RID: 10363 RVA: 0x000E05E4 File Offset: 0x000DE7E4
	// (set) Token: 0x0600287C RID: 10364 RVA: 0x000E060C File Offset: 0x000DE80C
	public unsafe float WhiteBlackWidthRatio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_WhiteBlackWidthRatio);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_WhiteBlackWidthRatio)) = value;
		}
	}

	// Token: 0x1700078C RID: 1932
	// (get) Token: 0x0600287D RID: 10365 RVA: 0x000E0630 File Offset: 0x000DE830
	// (set) Token: 0x0600287E RID: 10366 RVA: 0x000E0658 File Offset: 0x000DE858
	public unsafe float NoteCornerRoundness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteCornerRoundness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteCornerRoundness)) = value;
		}
	}

	// Token: 0x1700078D RID: 1933
	// (get) Token: 0x0600287F RID: 10367 RVA: 0x000E067C File Offset: 0x000DE87C
	// (set) Token: 0x06002880 RID: 10368 RVA: 0x000E06A4 File Offset: 0x000DE8A4
	public unsafe float NoteEdgeWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteEdgeWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteEdgeWidth)) = value;
		}
	}

	// Token: 0x1700078E RID: 1934
	// (get) Token: 0x06002881 RID: 10369 RVA: 0x000E06C8 File Offset: 0x000DE8C8
	// (set) Token: 0x06002882 RID: 10370 RVA: 0x000E06F0 File Offset: 0x000DE8F0
	public unsafe float NoteOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteOpacity)) = value;
		}
	}

	// Token: 0x1700078F RID: 1935
	// (get) Token: 0x06002883 RID: 10371 RVA: 0x000E0714 File Offset: 0x000DE914
	// (set) Token: 0x06002884 RID: 10372 RVA: 0x000E073C File Offset: 0x000DE93C
	public unsafe float NotePositionDistortion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NotePositionDistortion);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NotePositionDistortion)) = value;
		}
	}

	// Token: 0x17000790 RID: 1936
	// (get) Token: 0x06002885 RID: 10373 RVA: 0x000E0760 File Offset: 0x000DE960
	// (set) Token: 0x06002886 RID: 10374 RVA: 0x000E0788 File Offset: 0x000DE988
	public unsafe float NoteDepth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteDepth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteDepth)) = value;
		}
	}

	// Token: 0x17000791 RID: 1937
	// (get) Token: 0x06002887 RID: 10375 RVA: 0x000E07AC File Offset: 0x000DE9AC
	// (set) Token: 0x06002888 RID: 10376 RVA: 0x000E07D4 File Offset: 0x000DE9D4
	public unsafe float BumpTextureScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BumpTextureScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BumpTextureScale)) = value;
		}
	}

	// Token: 0x17000792 RID: 1938
	// (get) Token: 0x06002889 RID: 10377 RVA: 0x000E07F8 File Offset: 0x000DE9F8
	// (set) Token: 0x0600288A RID: 10378 RVA: 0x000E0820 File Offset: 0x000DEA20
	public unsafe float BlackKeyDarkness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BlackKeyDarkness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BlackKeyDarkness)) = value;
		}
	}

	// Token: 0x17000793 RID: 1939
	// (get) Token: 0x0600288B RID: 10379 RVA: 0x000E0844 File Offset: 0x000DEA44
	// (set) Token: 0x0600288C RID: 10380 RVA: 0x000E086C File Offset: 0x000DEA6C
	public unsafe bool NoteTextureReflectionOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureReflectionOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureReflectionOn)) = value;
		}
	}

	// Token: 0x17000794 RID: 1940
	// (get) Token: 0x0600288D RID: 10381 RVA: 0x000E0890 File Offset: 0x000DEA90
	// (set) Token: 0x0600288E RID: 10382 RVA: 0x000E08B8 File Offset: 0x000DEAB8
	public unsafe bool NoteColorReflectionsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteColorReflectionsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteColorReflectionsOn)) = value;
		}
	}

	// Token: 0x17000795 RID: 1941
	// (get) Token: 0x0600288F RID: 10383 RVA: 0x000E08DC File Offset: 0x000DEADC
	// (set) Token: 0x06002890 RID: 10384 RVA: 0x000E0904 File Offset: 0x000DEB04
	public unsafe float NoteReflectivity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteReflectivity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteReflectivity)) = value;
		}
	}

	// Token: 0x17000796 RID: 1942
	// (get) Token: 0x06002891 RID: 10385 RVA: 0x000E0928 File Offset: 0x000DEB28
	// (set) Token: 0x06002892 RID: 10386 RVA: 0x000E095C File Offset: 0x000DEB5C
	public unsafe ReflectionProbe ReflectionProbe
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ReflectionProbe);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionProbe>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ReflectionProbe), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000797 RID: 1943
	// (get) Token: 0x06002893 RID: 10387 RVA: 0x000E0984 File Offset: 0x000DEB84
	// (set) Token: 0x06002894 RID: 10388 RVA: 0x000E09AC File Offset: 0x000DEBAC
	public unsafe Color SelectedNoteColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SelectedNoteColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SelectedNoteColor)) = value;
		}
	}

	// Token: 0x17000798 RID: 1944
	// (get) Token: 0x06002895 RID: 10389 RVA: 0x000E09D0 File Offset: 0x000DEBD0
	// (set) Token: 0x06002896 RID: 10390 RVA: 0x000E09F8 File Offset: 0x000DEBF8
	public unsafe bool BarLinesOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BarLinesOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BarLinesOn)) = value;
		}
	}

	// Token: 0x17000799 RID: 1945
	// (get) Token: 0x06002897 RID: 10391 RVA: 0x000E0A1C File Offset: 0x000DEC1C
	// (set) Token: 0x06002898 RID: 10392 RVA: 0x000E0A44 File Offset: 0x000DEC44
	public unsafe float BarLinesOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BarLinesOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BarLinesOpacity)) = value;
		}
	}

	// Token: 0x1700079A RID: 1946
	// (get) Token: 0x06002899 RID: 10393 RVA: 0x000E0A68 File Offset: 0x000DEC68
	// (set) Token: 0x0600289A RID: 10394 RVA: 0x000E0A90 File Offset: 0x000DEC90
	public unsafe float BarLineWidthConstant
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BarLineWidthConstant);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BarLineWidthConstant)) = value;
		}
	}

	// Token: 0x1700079B RID: 1947
	// (get) Token: 0x0600289B RID: 10395 RVA: 0x000E0AB4 File Offset: 0x000DECB4
	// (set) Token: 0x0600289C RID: 10396 RVA: 0x000E0ADC File Offset: 0x000DECDC
	public unsafe bool KeyGuidesOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyGuidesOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyGuidesOn)) = value;
		}
	}

	// Token: 0x1700079C RID: 1948
	// (get) Token: 0x0600289D RID: 10397 RVA: 0x000E0B00 File Offset: 0x000DED00
	// (set) Token: 0x0600289E RID: 10398 RVA: 0x000E0B28 File Offset: 0x000DED28
	public unsafe float KeyGuidesOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyGuidesOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyGuidesOpacity)) = value;
		}
	}

	// Token: 0x1700079D RID: 1949
	// (get) Token: 0x0600289F RID: 10399 RVA: 0x000E0B4C File Offset: 0x000DED4C
	// (set) Token: 0x060028A0 RID: 10400 RVA: 0x000E0B74 File Offset: 0x000DED74
	public unsafe Preferences.EnumNPublicSealedvaOcWhAlSo5vUnique KeyLabelsMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyLabelsMode);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyLabelsMode)) = value;
		}
	}

	// Token: 0x1700079E RID: 1950
	// (get) Token: 0x060028A1 RID: 10401 RVA: 0x000E0B98 File Offset: 0x000DED98
	// (set) Token: 0x060028A2 RID: 10402 RVA: 0x000E0BC0 File Offset: 0x000DEDC0
	public unsafe float KeyLabelsOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyLabelsOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyLabelsOpacity)) = value;
		}
	}

	// Token: 0x1700079F RID: 1951
	// (get) Token: 0x060028A3 RID: 10403 RVA: 0x000E0BE4 File Offset: 0x000DEDE4
	// (set) Token: 0x060028A4 RID: 10404 RVA: 0x000E0C0C File Offset: 0x000DEE0C
	public unsafe bool KeySignatureOverride
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeySignatureOverride);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeySignatureOverride)) = value;
		}
	}

	// Token: 0x170007A0 RID: 1952
	// (get) Token: 0x060028A5 RID: 10405 RVA: 0x000E0C30 File Offset: 0x000DEE30
	// (set) Token: 0x060028A6 RID: 10406 RVA: 0x000E0C58 File Offset: 0x000DEE58
	public unsafe bool KeySignatureOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeySignatureOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeySignatureOn)) = value;
		}
	}

	// Token: 0x170007A1 RID: 1953
	// (get) Token: 0x060028A7 RID: 10407 RVA: 0x000E0C7C File Offset: 0x000DEE7C
	// (set) Token: 0x060028A8 RID: 10408 RVA: 0x000E0CA4 File Offset: 0x000DEEA4
	public unsafe bool TimeSignatureOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TimeSignatureOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TimeSignatureOn)) = value;
		}
	}

	// Token: 0x170007A2 RID: 1954
	// (get) Token: 0x060028A9 RID: 10409 RVA: 0x000E0CC8 File Offset: 0x000DEEC8
	// (set) Token: 0x060028AA RID: 10410 RVA: 0x000E0CF0 File Offset: 0x000DEEF0
	public unsafe bool AspectGuideOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AspectGuideOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AspectGuideOn)) = value;
		}
	}

	// Token: 0x170007A3 RID: 1955
	// (get) Token: 0x060028AB RID: 10411 RVA: 0x000E0D14 File Offset: 0x000DEF14
	// (set) Token: 0x060028AC RID: 10412 RVA: 0x000E0D3D File Offset: 0x000DEF3D
	public unsafe string GradientDirection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientDirection);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientDirection), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007A4 RID: 1956
	// (get) Token: 0x060028AD RID: 10413 RVA: 0x000E0D64 File Offset: 0x000DEF64
	// (set) Token: 0x060028AE RID: 10414 RVA: 0x000E0D8C File Offset: 0x000DEF8C
	public unsafe float GradientAngle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientAngle);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientAngle)) = value;
		}
	}

	// Token: 0x170007A5 RID: 1957
	// (get) Token: 0x060028AF RID: 10415 RVA: 0x000E0DB0 File Offset: 0x000DEFB0
	// (set) Token: 0x060028B0 RID: 10416 RVA: 0x000E0DD8 File Offset: 0x000DEFD8
	public unsafe bool pianoRollMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_pianoRollMode);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_pianoRollMode)) = value;
		}
	}

	// Token: 0x170007A6 RID: 1958
	// (get) Token: 0x060028B1 RID: 10417 RVA: 0x000E0DFC File Offset: 0x000DEFFC
	// (set) Token: 0x060028B2 RID: 10418 RVA: 0x000E0E24 File Offset: 0x000DF024
	public unsafe bool SustainHoldOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SustainHoldOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SustainHoldOn)) = value;
		}
	}

	// Token: 0x170007A7 RID: 1959
	// (get) Token: 0x060028B3 RID: 10419 RVA: 0x000E0E48 File Offset: 0x000DF048
	// (set) Token: 0x060028B4 RID: 10420 RVA: 0x000E0E70 File Offset: 0x000DF070
	public unsafe bool KeyboardSustainHoldOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardSustainHoldOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardSustainHoldOn)) = value;
		}
	}

	// Token: 0x170007A8 RID: 1960
	// (get) Token: 0x060028B5 RID: 10421 RVA: 0x000E0E94 File Offset: 0x000DF094
	// (set) Token: 0x060028B6 RID: 10422 RVA: 0x000E0EBC File Offset: 0x000DF0BC
	public unsafe bool KeyboardOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardOn)) = value;
		}
	}

	// Token: 0x170007A9 RID: 1961
	// (get) Token: 0x060028B7 RID: 10423 RVA: 0x000E0EE0 File Offset: 0x000DF0E0
	// (set) Token: 0x060028B8 RID: 10424 RVA: 0x000E0F08 File Offset: 0x000DF108
	public unsafe bool KeyTextureOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyTextureOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyTextureOn)) = value;
		}
	}

	// Token: 0x170007AA RID: 1962
	// (get) Token: 0x060028B9 RID: 10425 RVA: 0x000E0F2C File Offset: 0x000DF12C
	// (set) Token: 0x060028BA RID: 10426 RVA: 0x000E0F54 File Offset: 0x000DF154
	public unsafe bool NoteLabelsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelsOn)) = value;
		}
	}

	// Token: 0x170007AB RID: 1963
	// (get) Token: 0x060028BB RID: 10427 RVA: 0x000E0F78 File Offset: 0x000DF178
	// (set) Token: 0x060028BC RID: 10428 RVA: 0x000E0FA1 File Offset: 0x000DF1A1
	public unsafe string NoteLabelType
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelType);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelType), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007AC RID: 1964
	// (get) Token: 0x060028BD RID: 10429 RVA: 0x000E0FC8 File Offset: 0x000DF1C8
	// (set) Token: 0x060028BE RID: 10430 RVA: 0x000E0FF0 File Offset: 0x000DF1F0
	public unsafe float NoteLabelSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelSize)) = value;
		}
	}

	// Token: 0x170007AD RID: 1965
	// (get) Token: 0x060028BF RID: 10431 RVA: 0x000E1014 File Offset: 0x000DF214
	// (set) Token: 0x060028C0 RID: 10432 RVA: 0x000E103C File Offset: 0x000DF23C
	public unsafe float NoteLabelOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelOpacity)) = value;
		}
	}

	// Token: 0x170007AE RID: 1966
	// (get) Token: 0x060028C1 RID: 10433 RVA: 0x000E1060 File Offset: 0x000DF260
	// (set) Token: 0x060028C2 RID: 10434 RVA: 0x000E1088 File Offset: 0x000DF288
	public unsafe float NoteLabelSizeRatio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelSizeRatio);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLabelSizeRatio)) = value;
		}
	}

	// Token: 0x170007AF RID: 1967
	// (get) Token: 0x060028C3 RID: 10435 RVA: 0x000E10AC File Offset: 0x000DF2AC
	// (set) Token: 0x060028C4 RID: 10436 RVA: 0x000E10D4 File Offset: 0x000DF2D4
	public unsafe bool ParticlesOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticlesOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticlesOn)) = value;
		}
	}

	// Token: 0x170007B0 RID: 1968
	// (get) Token: 0x060028C5 RID: 10437 RVA: 0x000E10F8 File Offset: 0x000DF2F8
	// (set) Token: 0x060028C6 RID: 10438 RVA: 0x000E1120 File Offset: 0x000DF320
	public unsafe bool MainParticlesOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MainParticlesOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MainParticlesOn)) = value;
		}
	}

	// Token: 0x170007B1 RID: 1969
	// (get) Token: 0x060028C7 RID: 10439 RVA: 0x000E1144 File Offset: 0x000DF344
	// (set) Token: 0x060028C8 RID: 10440 RVA: 0x000E116C File Offset: 0x000DF36C
	public unsafe bool ParticleStreakletsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleStreakletsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleStreakletsOn)) = value;
		}
	}

	// Token: 0x170007B2 RID: 1970
	// (get) Token: 0x060028C9 RID: 10441 RVA: 0x000E1190 File Offset: 0x000DF390
	// (set) Token: 0x060028CA RID: 10442 RVA: 0x000E11B8 File Offset: 0x000DF3B8
	public unsafe bool ParticleSmokeOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSmokeOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ParticleSmokeOn)) = value;
		}
	}

	// Token: 0x170007B3 RID: 1971
	// (get) Token: 0x060028CB RID: 10443 RVA: 0x000E11DC File Offset: 0x000DF3DC
	// (set) Token: 0x060028CC RID: 10444 RVA: 0x000E1204 File Offset: 0x000DF404
	public unsafe bool LightsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightsOn)) = value;
		}
	}

	// Token: 0x170007B4 RID: 1972
	// (get) Token: 0x060028CD RID: 10445 RVA: 0x000E1228 File Offset: 0x000DF428
	// (set) Token: 0x060028CE RID: 10446 RVA: 0x000E1250 File Offset: 0x000DF450
	public unsafe bool LightGlowOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightGlowOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightGlowOn)) = value;
		}
	}

	// Token: 0x170007B5 RID: 1973
	// (get) Token: 0x060028CF RID: 10447 RVA: 0x000E1274 File Offset: 0x000DF474
	// (set) Token: 0x060028D0 RID: 10448 RVA: 0x000E129C File Offset: 0x000DF49C
	public unsafe bool LightRaysOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightRaysOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightRaysOn)) = value;
		}
	}

	// Token: 0x170007B6 RID: 1974
	// (get) Token: 0x060028D1 RID: 10449 RVA: 0x000E12C0 File Offset: 0x000DF4C0
	// (set) Token: 0x060028D2 RID: 10450 RVA: 0x000E12E8 File Offset: 0x000DF4E8
	public unsafe bool BrightCenterLightsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BrightCenterLightsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BrightCenterLightsOn)) = value;
		}
	}

	// Token: 0x170007B7 RID: 1975
	// (get) Token: 0x060028D3 RID: 10451 RVA: 0x000E130C File Offset: 0x000DF50C
	// (set) Token: 0x060028D4 RID: 10452 RVA: 0x000E1334 File Offset: 0x000DF534
	public unsafe float LightGlowScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightGlowScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightGlowScale)) = value;
		}
	}

	// Token: 0x170007B8 RID: 1976
	// (get) Token: 0x060028D5 RID: 10453 RVA: 0x000E1358 File Offset: 0x000DF558
	// (set) Token: 0x060028D6 RID: 10454 RVA: 0x000E1380 File Offset: 0x000DF580
	public unsafe float LightGlowStrength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightGlowStrength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightGlowStrength)) = value;
		}
	}

	// Token: 0x170007B9 RID: 1977
	// (get) Token: 0x060028D7 RID: 10455 RVA: 0x000E13A4 File Offset: 0x000DF5A4
	// (set) Token: 0x060028D8 RID: 10456 RVA: 0x000E13CC File Offset: 0x000DF5CC
	public unsafe float LightRayOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightRayOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightRayOpacity)) = value;
		}
	}

	// Token: 0x170007BA RID: 1978
	// (get) Token: 0x060028D9 RID: 10457 RVA: 0x000E13F0 File Offset: 0x000DF5F0
	// (set) Token: 0x060028DA RID: 10458 RVA: 0x000E1418 File Offset: 0x000DF618
	public unsafe float BrightCenterScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BrightCenterScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BrightCenterScale)) = value;
		}
	}

	// Token: 0x170007BB RID: 1979
	// (get) Token: 0x060028DB RID: 10459 RVA: 0x000E143C File Offset: 0x000DF63C
	// (set) Token: 0x060028DC RID: 10460 RVA: 0x000E1464 File Offset: 0x000DF664
	public unsafe float BrightCenterOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BrightCenterOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BrightCenterOpacity)) = value;
		}
	}

	// Token: 0x170007BC RID: 1980
	// (get) Token: 0x060028DD RID: 10461 RVA: 0x000E1488 File Offset: 0x000DF688
	// (set) Token: 0x060028DE RID: 10462 RVA: 0x000E14B0 File Offset: 0x000DF6B0
	public unsafe bool LightsAboveVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightsAboveVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightsAboveVideo)) = value;
		}
	}

	// Token: 0x170007BD RID: 1981
	// (get) Token: 0x060028DF RID: 10463 RVA: 0x000E14D4 File Offset: 0x000DF6D4
	// (set) Token: 0x060028E0 RID: 10464 RVA: 0x000E14FC File Offset: 0x000DF6FC
	public unsafe bool ArtificialShadowsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ArtificialShadowsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ArtificialShadowsOn)) = value;
		}
	}

	// Token: 0x170007BE RID: 1982
	// (get) Token: 0x060028E1 RID: 10465 RVA: 0x000E1520 File Offset: 0x000DF720
	// (set) Token: 0x060028E2 RID: 10466 RVA: 0x000E1548 File Offset: 0x000DF748
	public unsafe bool KeyLabelsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyLabelsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyLabelsOn)) = value;
		}
	}

	// Token: 0x170007BF RID: 1983
	// (get) Token: 0x060028E3 RID: 10467 RVA: 0x000E156C File Offset: 0x000DF76C
	// (set) Token: 0x060028E4 RID: 10468 RVA: 0x000E1594 File Offset: 0x000DF794
	public unsafe bool GlowMasterOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowMasterOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowMasterOn)) = value;
		}
	}

	// Token: 0x170007C0 RID: 1984
	// (get) Token: 0x060028E5 RID: 10469 RVA: 0x000E15B8 File Offset: 0x000DF7B8
	// (set) Token: 0x060028E6 RID: 10470 RVA: 0x000E15E0 File Offset: 0x000DF7E0
	public unsafe bool NoteGlowOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteGlowOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteGlowOn)) = value;
		}
	}

	// Token: 0x170007C1 RID: 1985
	// (get) Token: 0x060028E7 RID: 10471 RVA: 0x000E1604 File Offset: 0x000DF804
	// (set) Token: 0x060028E8 RID: 10472 RVA: 0x000E162C File Offset: 0x000DF82C
	public unsafe float GlowBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowBrightness)) = value;
		}
	}

	// Token: 0x170007C2 RID: 1986
	// (get) Token: 0x060028E9 RID: 10473 RVA: 0x000E1650 File Offset: 0x000DF850
	// (set) Token: 0x060028EA RID: 10474 RVA: 0x000E1678 File Offset: 0x000DF878
	public unsafe float GlowIntensity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowIntensity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowIntensity)) = value;
		}
	}

	// Token: 0x170007C3 RID: 1987
	// (get) Token: 0x060028EB RID: 10475 RVA: 0x000E169C File Offset: 0x000DF89C
	// (set) Token: 0x060028EC RID: 10476 RVA: 0x000E16C4 File Offset: 0x000DF8C4
	public unsafe float GlowScatter
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowScatter);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowScatter)) = value;
		}
	}

	// Token: 0x170007C4 RID: 1988
	// (get) Token: 0x060028ED RID: 10477 RVA: 0x000E16E8 File Offset: 0x000DF8E8
	// (set) Token: 0x060028EE RID: 10478 RVA: 0x000E1710 File Offset: 0x000DF910
	public unsafe float GlowOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowOpacity)) = value;
		}
	}

	// Token: 0x170007C5 RID: 1989
	// (get) Token: 0x060028EF RID: 10479 RVA: 0x000E1734 File Offset: 0x000DF934
	// (set) Token: 0x060028F0 RID: 10480 RVA: 0x000E175D File Offset: 0x000DF95D
	public unsafe string GlowSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowSize);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GlowSize), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007C6 RID: 1990
	// (get) Token: 0x060028F1 RID: 10481 RVA: 0x000E1784 File Offset: 0x000DF984
	// (set) Token: 0x060028F2 RID: 10482 RVA: 0x000E17AC File Offset: 0x000DF9AC
	public unsafe bool BloomOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomOn)) = value;
		}
	}

	// Token: 0x170007C7 RID: 1991
	// (get) Token: 0x060028F3 RID: 10483 RVA: 0x000E17D0 File Offset: 0x000DF9D0
	// (set) Token: 0x060028F4 RID: 10484 RVA: 0x000E17F8 File Offset: 0x000DF9F8
	public unsafe float BloomIntensity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomIntensity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomIntensity)) = value;
		}
	}

	// Token: 0x170007C8 RID: 1992
	// (get) Token: 0x060028F5 RID: 10485 RVA: 0x000E181C File Offset: 0x000DFA1C
	// (set) Token: 0x060028F6 RID: 10486 RVA: 0x000E1844 File Offset: 0x000DFA44
	public unsafe float BloomScatter
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomScatter);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomScatter)) = value;
		}
	}

	// Token: 0x170007C9 RID: 1993
	// (get) Token: 0x060028F7 RID: 10487 RVA: 0x000E1868 File Offset: 0x000DFA68
	// (set) Token: 0x060028F8 RID: 10488 RVA: 0x000E1890 File Offset: 0x000DFA90
	public unsafe float BloomThreshold
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomThreshold);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomThreshold)) = value;
		}
	}

	// Token: 0x170007CA RID: 1994
	// (get) Token: 0x060028F9 RID: 10489 RVA: 0x000E18B4 File Offset: 0x000DFAB4
	// (set) Token: 0x060028FA RID: 10490 RVA: 0x000E18DC File Offset: 0x000DFADC
	public unsafe bool BloomAffectsParticles
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomAffectsParticles);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BloomAffectsParticles)) = value;
		}
	}

	// Token: 0x170007CB RID: 1995
	// (get) Token: 0x060028FB RID: 10491 RVA: 0x000E1900 File Offset: 0x000DFB00
	// (set) Token: 0x060028FC RID: 10492 RVA: 0x000E1928 File Offset: 0x000DFB28
	public unsafe bool NoteOutlineOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteOutlineOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteOutlineOn)) = value;
		}
	}

	// Token: 0x170007CC RID: 1996
	// (get) Token: 0x060028FD RID: 10493 RVA: 0x000E194C File Offset: 0x000DFB4C
	// (set) Token: 0x060028FE RID: 10494 RVA: 0x000E1974 File Offset: 0x000DFB74
	public unsafe bool KeyboardSaberOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardSaberOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardSaberOn)) = value;
		}
	}

	// Token: 0x170007CD RID: 1997
	// (get) Token: 0x060028FF RID: 10495 RVA: 0x000E1998 File Offset: 0x000DFB98
	// (set) Token: 0x06002900 RID: 10496 RVA: 0x000E19C0 File Offset: 0x000DFBC0
	public unsafe bool KeyboardSaberTurningOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardSaberTurningOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardSaberTurningOn)) = value;
		}
	}

	// Token: 0x170007CE RID: 1998
	// (get) Token: 0x06002901 RID: 10497 RVA: 0x000E19E4 File Offset: 0x000DFBE4
	// (set) Token: 0x06002902 RID: 10498 RVA: 0x000E1A0C File Offset: 0x000DFC0C
	public unsafe float OutlineWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineWidth)) = value;
		}
	}

	// Token: 0x170007CF RID: 1999
	// (get) Token: 0x06002903 RID: 10499 RVA: 0x000E1A30 File Offset: 0x000DFC30
	// (set) Token: 0x06002904 RID: 10500 RVA: 0x000E1A58 File Offset: 0x000DFC58
	public unsafe Color OutlineColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineColor)) = value;
		}
	}

	// Token: 0x170007D0 RID: 2000
	// (get) Token: 0x06002905 RID: 10501 RVA: 0x000E1A7C File Offset: 0x000DFC7C
	// (set) Token: 0x06002906 RID: 10502 RVA: 0x000E1AA4 File Offset: 0x000DFCA4
	public unsafe float OutlineDepth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineDepth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineDepth)) = value;
		}
	}

	// Token: 0x170007D1 RID: 2001
	// (get) Token: 0x06002907 RID: 10503 RVA: 0x000E1AC8 File Offset: 0x000DFCC8
	// (set) Token: 0x06002908 RID: 10504 RVA: 0x000E1AF0 File Offset: 0x000DFCF0
	public unsafe float OutlineBlend
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineBlend);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineBlend)) = value;
		}
	}

	// Token: 0x170007D2 RID: 2002
	// (get) Token: 0x06002909 RID: 10505 RVA: 0x000E1B14 File Offset: 0x000DFD14
	// (set) Token: 0x0600290A RID: 10506 RVA: 0x000E1B3C File Offset: 0x000DFD3C
	public unsafe float OutlineBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_OutlineBrightness)) = value;
		}
	}

	// Token: 0x170007D3 RID: 2003
	// (get) Token: 0x0600290B RID: 10507 RVA: 0x000E1B60 File Offset: 0x000DFD60
	// (set) Token: 0x0600290C RID: 10508 RVA: 0x000E1B88 File Offset: 0x000DFD88
	public unsafe bool NoteLight1On
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1On);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1On)) = value;
		}
	}

	// Token: 0x170007D4 RID: 2004
	// (get) Token: 0x0600290D RID: 10509 RVA: 0x000E1BAC File Offset: 0x000DFDAC
	// (set) Token: 0x0600290E RID: 10510 RVA: 0x000E1BD4 File Offset: 0x000DFDD4
	public unsafe float NoteLight1Intensity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1Intensity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1Intensity)) = value;
		}
	}

	// Token: 0x170007D5 RID: 2005
	// (get) Token: 0x0600290F RID: 10511 RVA: 0x000E1BF8 File Offset: 0x000DFDF8
	// (set) Token: 0x06002910 RID: 10512 RVA: 0x000E1C20 File Offset: 0x000DFE20
	public unsafe float NoteLight1AngleX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1AngleX);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1AngleX)) = value;
		}
	}

	// Token: 0x170007D6 RID: 2006
	// (get) Token: 0x06002911 RID: 10513 RVA: 0x000E1C44 File Offset: 0x000DFE44
	// (set) Token: 0x06002912 RID: 10514 RVA: 0x000E1C6C File Offset: 0x000DFE6C
	public unsafe float NoteLight1AngleY
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1AngleY);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight1AngleY)) = value;
		}
	}

	// Token: 0x170007D7 RID: 2007
	// (get) Token: 0x06002913 RID: 10515 RVA: 0x000E1C90 File Offset: 0x000DFE90
	// (set) Token: 0x06002914 RID: 10516 RVA: 0x000E1CB8 File Offset: 0x000DFEB8
	public unsafe bool NoteLight2On
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2On);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2On)) = value;
		}
	}

	// Token: 0x170007D8 RID: 2008
	// (get) Token: 0x06002915 RID: 10517 RVA: 0x000E1CDC File Offset: 0x000DFEDC
	// (set) Token: 0x06002916 RID: 10518 RVA: 0x000E1D04 File Offset: 0x000DFF04
	public unsafe float NoteLight2Intensity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2Intensity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2Intensity)) = value;
		}
	}

	// Token: 0x170007D9 RID: 2009
	// (get) Token: 0x06002917 RID: 10519 RVA: 0x000E1D28 File Offset: 0x000DFF28
	// (set) Token: 0x06002918 RID: 10520 RVA: 0x000E1D50 File Offset: 0x000DFF50
	public unsafe float NoteLight2AngleX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2AngleX);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2AngleX)) = value;
		}
	}

	// Token: 0x170007DA RID: 2010
	// (get) Token: 0x06002919 RID: 10521 RVA: 0x000E1D74 File Offset: 0x000DFF74
	// (set) Token: 0x0600291A RID: 10522 RVA: 0x000E1D9C File Offset: 0x000DFF9C
	public unsafe float NoteLight2AngleY
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2AngleY);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLight2AngleY)) = value;
		}
	}

	// Token: 0x170007DB RID: 2011
	// (get) Token: 0x0600291B RID: 10523 RVA: 0x000E1DC0 File Offset: 0x000DFFC0
	// (set) Token: 0x0600291C RID: 10524 RVA: 0x000E1DE8 File Offset: 0x000DFFE8
	public unsafe float NoteLightAmbient
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLightAmbient);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteLightAmbient)) = value;
		}
	}

	// Token: 0x170007DC RID: 2012
	// (get) Token: 0x0600291D RID: 10525 RVA: 0x000E1E0C File Offset: 0x000E000C
	// (set) Token: 0x0600291E RID: 10526 RVA: 0x000E1E35 File Offset: 0x000E0035
	public unsafe string SaberVideoFile
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberVideoFile);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberVideoFile), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007DD RID: 2013
	// (get) Token: 0x0600291F RID: 10527 RVA: 0x000E1E5C File Offset: 0x000E005C
	// (set) Token: 0x06002920 RID: 10528 RVA: 0x000E1E84 File Offset: 0x000E0084
	public unsafe float keyHue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyHue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyHue)) = value;
		}
	}

	// Token: 0x170007DE RID: 2014
	// (get) Token: 0x06002921 RID: 10529 RVA: 0x000E1EA8 File Offset: 0x000E00A8
	// (set) Token: 0x06002922 RID: 10530 RVA: 0x000E1EDC File Offset: 0x000E00DC
	public unsafe List<SeeMusicSettingsSave> undoHistory
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_undoHistory);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SeeMusicSettingsSave>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_undoHistory), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007DF RID: 2015
	// (get) Token: 0x06002923 RID: 10531 RVA: 0x000E1F04 File Offset: 0x000E0104
	// (set) Token: 0x06002924 RID: 10532 RVA: 0x000E1F38 File Offset: 0x000E0138
	public unsafe Il2CppStructArray<Color> PitchColors
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PitchColors);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PitchColors), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007E0 RID: 2016
	// (get) Token: 0x06002925 RID: 10533 RVA: 0x000E1F60 File Offset: 0x000E0160
	// (set) Token: 0x06002926 RID: 10534 RVA: 0x000E1F94 File Offset: 0x000E0194
	public unsafe Il2CppStructArray<Color> TrackColors
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TrackColors);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TrackColors), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007E1 RID: 2017
	// (get) Token: 0x06002927 RID: 10535 RVA: 0x000E1FBC File Offset: 0x000E01BC
	// (set) Token: 0x06002928 RID: 10536 RVA: 0x000E1FE4 File Offset: 0x000E01E4
	public unsafe bool UseChannelForTrackColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseChannelForTrackColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseChannelForTrackColor)) = value;
		}
	}

	// Token: 0x170007E2 RID: 2018
	// (get) Token: 0x06002929 RID: 10537 RVA: 0x000E2008 File Offset: 0x000E0208
	// (set) Token: 0x0600292A RID: 10538 RVA: 0x000E2030 File Offset: 0x000E0230
	public unsafe int NumberOfTracks
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NumberOfTracks);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NumberOfTracks)) = value;
		}
	}

	// Token: 0x170007E3 RID: 2019
	// (get) Token: 0x0600292B RID: 10539 RVA: 0x000E2054 File Offset: 0x000E0254
	// (set) Token: 0x0600292C RID: 10540 RVA: 0x000E207C File Offset: 0x000E027C
	public unsafe int NumberOfGradientColors
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NumberOfGradientColors);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NumberOfGradientColors)) = value;
		}
	}

	// Token: 0x170007E4 RID: 2020
	// (get) Token: 0x0600292D RID: 10541 RVA: 0x000E20A0 File Offset: 0x000E02A0
	// (set) Token: 0x0600292E RID: 10542 RVA: 0x000E20C9 File Offset: 0x000E02C9
	public unsafe string TrackColorMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TrackColorMode);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TrackColorMode), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007E5 RID: 2021
	// (get) Token: 0x0600292F RID: 10543 RVA: 0x000E20F0 File Offset: 0x000E02F0
	// (set) Token: 0x06002930 RID: 10544 RVA: 0x000E2118 File Offset: 0x000E0318
	public unsafe bool RandomTrackColorOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomTrackColorOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomTrackColorOn)) = value;
		}
	}

	// Token: 0x170007E6 RID: 2022
	// (get) Token: 0x06002931 RID: 10545 RVA: 0x000E213C File Offset: 0x000E033C
	// (set) Token: 0x06002932 RID: 10546 RVA: 0x000E2170 File Offset: 0x000E0370
	public unsafe Il2CppStructArray<int> TrackDividePoints
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TrackDividePoints);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TrackDividePoints), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007E7 RID: 2023
	// (get) Token: 0x06002933 RID: 10547 RVA: 0x000E2198 File Offset: 0x000E0398
	// (set) Token: 0x06002934 RID: 10548 RVA: 0x000E21C0 File Offset: 0x000E03C0
	public unsafe Color BackgroundColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundColor)) = value;
		}
	}

	// Token: 0x170007E8 RID: 2024
	// (get) Token: 0x06002935 RID: 10549 RVA: 0x000E21E4 File Offset: 0x000E03E4
	// (set) Token: 0x06002936 RID: 10550 RVA: 0x000E220C File Offset: 0x000E040C
	public unsafe Color KeyColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyColor)) = value;
		}
	}

	// Token: 0x170007E9 RID: 2025
	// (get) Token: 0x06002937 RID: 10551 RVA: 0x000E2230 File Offset: 0x000E0430
	// (set) Token: 0x06002938 RID: 10552 RVA: 0x000E2258 File Offset: 0x000E0458
	public unsafe Color SaberColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberColor)) = value;
		}
	}

	// Token: 0x170007EA RID: 2026
	// (get) Token: 0x06002939 RID: 10553 RVA: 0x000E227C File Offset: 0x000E047C
	// (set) Token: 0x0600293A RID: 10554 RVA: 0x000E22A4 File Offset: 0x000E04A4
	public unsafe Color dynamicColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_dynamicColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_dynamicColor)) = value;
		}
	}

	// Token: 0x170007EB RID: 2027
	// (get) Token: 0x0600293B RID: 10555 RVA: 0x000E22C8 File Offset: 0x000E04C8
	// (set) Token: 0x0600293C RID: 10556 RVA: 0x000E22F0 File Offset: 0x000E04F0
	public unsafe bool CustomSaberColorOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CustomSaberColorOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CustomSaberColorOn)) = value;
		}
	}

	// Token: 0x170007EC RID: 2028
	// (get) Token: 0x0600293D RID: 10557 RVA: 0x000E2314 File Offset: 0x000E0514
	// (set) Token: 0x0600293E RID: 10558 RVA: 0x000E233C File Offset: 0x000E053C
	public unsafe float SaberPositionX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberPositionX);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberPositionX)) = value;
		}
	}

	// Token: 0x170007ED RID: 2029
	// (get) Token: 0x0600293F RID: 10559 RVA: 0x000E2360 File Offset: 0x000E0560
	// (set) Token: 0x06002940 RID: 10560 RVA: 0x000E2388 File Offset: 0x000E0588
	public unsafe float SaberScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberScale)) = value;
		}
	}

	// Token: 0x170007EE RID: 2030
	// (get) Token: 0x06002941 RID: 10561 RVA: 0x000E23AC File Offset: 0x000E05AC
	// (set) Token: 0x06002942 RID: 10562 RVA: 0x000E23D4 File Offset: 0x000E05D4
	public unsafe int ColorSaveActiveIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ColorSaveActiveIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ColorSaveActiveIndex)) = value;
		}
	}

	// Token: 0x170007EF RID: 2031
	// (get) Token: 0x06002943 RID: 10563 RVA: 0x000E23F8 File Offset: 0x000E05F8
	// (set) Token: 0x06002944 RID: 10564 RVA: 0x000E242C File Offset: 0x000E062C
	public unsafe List<ObjectPublicSiGLStFGICStPISiCoENUnique> ColorSaves
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ColorSaves);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicSiGLStFGICStPISiCoENUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ColorSaves), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F0 RID: 2032
	// (get) Token: 0x06002945 RID: 10565 RVA: 0x000E2454 File Offset: 0x000E0654
	// (set) Token: 0x06002946 RID: 10566 RVA: 0x000E247C File Offset: 0x000E067C
	public unsafe float colorBrightnessFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_colorBrightnessFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_colorBrightnessFactor)) = value;
		}
	}

	// Token: 0x170007F1 RID: 2033
	// (get) Token: 0x06002947 RID: 10567 RVA: 0x000E24A0 File Offset: 0x000E06A0
	// (set) Token: 0x06002948 RID: 10568 RVA: 0x000E24C8 File Offset: 0x000E06C8
	public unsafe float colorDarknessFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_colorDarknessFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_colorDarknessFactor)) = value;
		}
	}

	// Token: 0x170007F2 RID: 2034
	// (get) Token: 0x06002949 RID: 10569 RVA: 0x000E24EC File Offset: 0x000E06EC
	// (set) Token: 0x0600294A RID: 10570 RVA: 0x000E2520 File Offset: 0x000E0720
	public unsafe Il2CppStructArray<Color> GradientColors
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientColors);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientColors), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F3 RID: 2035
	// (get) Token: 0x0600294B RID: 10571 RVA: 0x000E2548 File Offset: 0x000E0748
	// (set) Token: 0x0600294C RID: 10572 RVA: 0x000E257C File Offset: 0x000E077C
	public unsafe Il2CppStructArray<float> GradientPoints
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientPoints);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_GradientPoints), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F4 RID: 2036
	// (get) Token: 0x0600294D RID: 10573 RVA: 0x000E25A4 File Offset: 0x000E07A4
	// (set) Token: 0x0600294E RID: 10574 RVA: 0x000E25D8 File Offset: 0x000E07D8
	public unsafe Gradient gradient
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_gradient);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_gradient), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F5 RID: 2037
	// (get) Token: 0x0600294F RID: 10575 RVA: 0x000E2600 File Offset: 0x000E0800
	// (set) Token: 0x06002950 RID: 10576 RVA: 0x000E2634 File Offset: 0x000E0834
	public unsafe Gradient PaletteGradient
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PaletteGradient);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PaletteGradient), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F6 RID: 2038
	// (get) Token: 0x06002951 RID: 10577 RVA: 0x000E265C File Offset: 0x000E085C
	// (set) Token: 0x06002952 RID: 10578 RVA: 0x000E2690 File Offset: 0x000E0890
	public unsafe Gradient SaberGradient
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberGradient);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SaberGradient), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F7 RID: 2039
	// (get) Token: 0x06002953 RID: 10579 RVA: 0x000E26B8 File Offset: 0x000E08B8
	// (set) Token: 0x06002954 RID: 10580 RVA: 0x000E26EC File Offset: 0x000E08EC
	public unsafe Gradient KeyboardGradient
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardGradient);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyboardGradient), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F8 RID: 2040
	// (get) Token: 0x06002955 RID: 10581 RVA: 0x000E2714 File Offset: 0x000E0914
	// (set) Token: 0x06002956 RID: 10582 RVA: 0x000E2748 File Offset: 0x000E0948
	public unsafe List<Color> channelColors
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_channelColors);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Color>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_channelColors), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170007F9 RID: 2041
	// (get) Token: 0x06002957 RID: 10583 RVA: 0x000E2770 File Offset: 0x000E0970
	// (set) Token: 0x06002958 RID: 10584 RVA: 0x000E2798 File Offset: 0x000E0998
	public unsafe bool colorByChannelMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_colorByChannelMode);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_colorByChannelMode)) = value;
		}
	}

	// Token: 0x170007FA RID: 2042
	// (get) Token: 0x06002959 RID: 10585 RVA: 0x000E27BC File Offset: 0x000E09BC
	// (set) Token: 0x0600295A RID: 10586 RVA: 0x000E27E5 File Offset: 0x000E09E5
	public unsafe string Key
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Key);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Key), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007FB RID: 2043
	// (get) Token: 0x0600295B RID: 10587 RVA: 0x000E280C File Offset: 0x000E0A0C
	// (set) Token: 0x0600295C RID: 10588 RVA: 0x000E2835 File Offset: 0x000E0A35
	public unsafe string KeyQuality
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyQuality);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_KeyQuality), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007FC RID: 2044
	// (get) Token: 0x0600295D RID: 10589 RVA: 0x000E285C File Offset: 0x000E0A5C
	// (set) Token: 0x0600295E RID: 10590 RVA: 0x000E2885 File Offset: 0x000E0A85
	public unsafe string AtonalAccidentals
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AtonalAccidentals);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AtonalAccidentals), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170007FD RID: 2045
	// (get) Token: 0x0600295F RID: 10591 RVA: 0x000E28AC File Offset: 0x000E0AAC
	// (set) Token: 0x06002960 RID: 10592 RVA: 0x000E28D4 File Offset: 0x000E0AD4
	public unsafe int undoHistoryIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_undoHistoryIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_undoHistoryIndex)) = value;
		}
	}

	// Token: 0x170007FE RID: 2046
	// (get) Token: 0x06002961 RID: 10593 RVA: 0x000E28F8 File Offset: 0x000E0AF8
	// (set) Token: 0x06002962 RID: 10594 RVA: 0x000E2920 File Offset: 0x000E0B20
	public unsafe bool keyboardReady
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyboardReady);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_keyboardReady)) = value;
		}
	}

	// Token: 0x170007FF RID: 2047
	// (get) Token: 0x06002963 RID: 10595 RVA: 0x000E2944 File Offset: 0x000E0B44
	// (set) Token: 0x06002964 RID: 10596 RVA: 0x000E296C File Offset: 0x000E0B6C
	public unsafe bool PitchDetectionOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PitchDetectionOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PitchDetectionOn)) = value;
		}
	}

	// Token: 0x17000800 RID: 2048
	// (get) Token: 0x06002965 RID: 10597 RVA: 0x000E2990 File Offset: 0x000E0B90
	// (set) Token: 0x06002966 RID: 10598 RVA: 0x000E29C4 File Offset: 0x000E0BC4
	public unsafe VideoRenderer videoCaptureCam
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoCaptureCam);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoRenderer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoCaptureCam), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000801 RID: 2049
	// (get) Token: 0x06002967 RID: 10599 RVA: 0x000E29EC File Offset: 0x000E0BEC
	// (set) Token: 0x06002968 RID: 10600 RVA: 0x000E2A14 File Offset: 0x000E0C14
	public unsafe bool UseMovieCapture
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseMovieCapture);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseMovieCapture)) = value;
		}
	}

	// Token: 0x17000802 RID: 2050
	// (get) Token: 0x06002969 RID: 10601 RVA: 0x000E2A38 File Offset: 0x000E0C38
	// (set) Token: 0x0600296A RID: 10602 RVA: 0x000E2A60 File Offset: 0x000E0C60
	public unsafe bool UseAVProVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseAVProVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseAVProVideo)) = value;
		}
	}

	// Token: 0x17000803 RID: 2051
	// (get) Token: 0x0600296B RID: 10603 RVA: 0x000E2A84 File Offset: 0x000E0C84
	// (set) Token: 0x0600296C RID: 10604 RVA: 0x000E2AAC File Offset: 0x000E0CAC
	public unsafe bool UseTextureFrameCount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseTextureFrameCount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseTextureFrameCount)) = value;
		}
	}

	// Token: 0x17000804 RID: 2052
	// (get) Token: 0x0600296D RID: 10605 RVA: 0x000E2AD0 File Offset: 0x000E0CD0
	// (set) Token: 0x0600296E RID: 10606 RVA: 0x000E2AF8 File Offset: 0x000E0CF8
	public unsafe bool UseAVProSeekCompleted
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseAVProSeekCompleted);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseAVProSeekCompleted)) = value;
		}
	}

	// Token: 0x17000805 RID: 2053
	// (get) Token: 0x0600296F RID: 10607 RVA: 0x000E2B1C File Offset: 0x000E0D1C
	// (set) Token: 0x06002970 RID: 10608 RVA: 0x000E2B44 File Offset: 0x000E0D44
	public unsafe bool UseAVProCamera
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseAVProCamera);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseAVProCamera)) = value;
		}
	}

	// Token: 0x17000806 RID: 2054
	// (get) Token: 0x06002971 RID: 10609 RVA: 0x000E2B68 File Offset: 0x000E0D68
	// (set) Token: 0x06002972 RID: 10610 RVA: 0x000E2B90 File Offset: 0x000E0D90
	public unsafe bool AVProVideoAllowed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AVProVideoAllowed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AVProVideoAllowed)) = value;
		}
	}

	// Token: 0x17000807 RID: 2055
	// (get) Token: 0x06002973 RID: 10611 RVA: 0x000E2BB4 File Offset: 0x000E0DB4
	// (set) Token: 0x06002974 RID: 10612 RVA: 0x000E2BDC File Offset: 0x000E0DDC
	public unsafe bool UseMIDIJack
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseMIDIJack);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseMIDIJack)) = value;
		}
	}

	// Token: 0x17000808 RID: 2056
	// (get) Token: 0x06002975 RID: 10613 RVA: 0x000E2C00 File Offset: 0x000E0E00
	// (set) Token: 0x06002976 RID: 10614 RVA: 0x000E2C28 File Offset: 0x000E0E28
	public unsafe bool LiveMIDIDelayOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LiveMIDIDelayOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LiveMIDIDelayOn)) = value;
		}
	}

	// Token: 0x17000809 RID: 2057
	// (get) Token: 0x06002977 RID: 10615 RVA: 0x000E2C4C File Offset: 0x000E0E4C
	// (set) Token: 0x06002978 RID: 10616 RVA: 0x000E2C74 File Offset: 0x000E0E74
	public unsafe float LiveMIDIDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LiveMIDIDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LiveMIDIDelay)) = value;
		}
	}

	// Token: 0x1700080A RID: 2058
	// (get) Token: 0x06002979 RID: 10617 RVA: 0x000E2C98 File Offset: 0x000E0E98
	// (set) Token: 0x0600297A RID: 10618 RVA: 0x000E2CC0 File Offset: 0x000E0EC0
	public unsafe bool MIDIVelocityBoostOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIVelocityBoostOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIVelocityBoostOn)) = value;
		}
	}

	// Token: 0x1700080B RID: 2059
	// (get) Token: 0x0600297B RID: 10619 RVA: 0x000E2CE4 File Offset: 0x000E0EE4
	// (set) Token: 0x0600297C RID: 10620 RVA: 0x000E2D0C File Offset: 0x000E0F0C
	public unsafe float MIDIVelocityBoost
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIVelocityBoost);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIVelocityBoost)) = value;
		}
	}

	// Token: 0x1700080C RID: 2060
	// (get) Token: 0x0600297D RID: 10621 RVA: 0x000E2D30 File Offset: 0x000E0F30
	// (set) Token: 0x0600297E RID: 10622 RVA: 0x000E2D58 File Offset: 0x000E0F58
	public unsafe float RenderVolumeBoost
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderVolumeBoost);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderVolumeBoost)) = value;
		}
	}

	// Token: 0x1700080D RID: 2061
	// (get) Token: 0x0600297F RID: 10623 RVA: 0x000E2D7C File Offset: 0x000E0F7C
	// (set) Token: 0x06002980 RID: 10624 RVA: 0x000E2DA4 File Offset: 0x000E0FA4
	public unsafe bool RecordMIDI
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordMIDI);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordMIDI)) = value;
		}
	}

	// Token: 0x1700080E RID: 2062
	// (get) Token: 0x06002981 RID: 10625 RVA: 0x000E2DC8 File Offset: 0x000E0FC8
	// (set) Token: 0x06002982 RID: 10626 RVA: 0x000E2DF0 File Offset: 0x000E0FF0
	public unsafe bool RecordAudio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordAudio);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordAudio)) = value;
		}
	}

	// Token: 0x1700080F RID: 2063
	// (get) Token: 0x06002983 RID: 10627 RVA: 0x000E2E14 File Offset: 0x000E1014
	// (set) Token: 0x06002984 RID: 10628 RVA: 0x000E2E3C File Offset: 0x000E103C
	public unsafe bool RecordVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordVideo)) = value;
		}
	}

	// Token: 0x17000810 RID: 2064
	// (get) Token: 0x06002985 RID: 10629 RVA: 0x000E2E60 File Offset: 0x000E1060
	// (set) Token: 0x06002986 RID: 10630 RVA: 0x000E2E88 File Offset: 0x000E1088
	public unsafe bool captureVideoByTrack
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_captureVideoByTrack);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_captureVideoByTrack)) = value;
		}
	}

	// Token: 0x17000811 RID: 2065
	// (get) Token: 0x06002987 RID: 10631 RVA: 0x000E2EAC File Offset: 0x000E10AC
	// (set) Token: 0x06002988 RID: 10632 RVA: 0x000E2ED4 File Offset: 0x000E10D4
	public unsafe bool videoMicEnabled
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoMicEnabled);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoMicEnabled)) = value;
		}
	}

	// Token: 0x17000812 RID: 2066
	// (get) Token: 0x06002989 RID: 10633 RVA: 0x000E2EF8 File Offset: 0x000E10F8
	// (set) Token: 0x0600298A RID: 10634 RVA: 0x000E2F20 File Offset: 0x000E1120
	public unsafe bool isRecording
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRecording);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRecording)) = value;
		}
	}

	// Token: 0x17000813 RID: 2067
	// (get) Token: 0x0600298B RID: 10635 RVA: 0x000E2F44 File Offset: 0x000E1144
	// (set) Token: 0x0600298C RID: 10636 RVA: 0x000E2F6C File Offset: 0x000E116C
	public unsafe bool isRecordingVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRecordingVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRecordingVideo)) = value;
		}
	}

	// Token: 0x17000814 RID: 2068
	// (get) Token: 0x0600298D RID: 10637 RVA: 0x000E2F90 File Offset: 0x000E1190
	// (set) Token: 0x0600298E RID: 10638 RVA: 0x000E2FB8 File Offset: 0x000E11B8
	public unsafe bool isCreatingVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isCreatingVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isCreatingVideo)) = value;
		}
	}

	// Token: 0x17000815 RID: 2069
	// (get) Token: 0x0600298F RID: 10639 RVA: 0x000E2FDC File Offset: 0x000E11DC
	// (set) Token: 0x06002990 RID: 10640 RVA: 0x000E3004 File Offset: 0x000E1204
	public unsafe bool recordCanceled
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_recordCanceled);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_recordCanceled)) = value;
		}
	}

	// Token: 0x17000816 RID: 2070
	// (get) Token: 0x06002991 RID: 10641 RVA: 0x000E3028 File Offset: 0x000E1228
	// (set) Token: 0x06002992 RID: 10642 RVA: 0x000E3050 File Offset: 0x000E1250
	public unsafe bool RenderAudio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderAudio);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderAudio)) = value;
		}
	}

	// Token: 0x17000817 RID: 2071
	// (get) Token: 0x06002993 RID: 10643 RVA: 0x000E3074 File Offset: 0x000E1274
	// (set) Token: 0x06002994 RID: 10644 RVA: 0x000E309C File Offset: 0x000E129C
	public unsafe bool renderAudioFirst
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_renderAudioFirst);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_renderAudioFirst)) = value;
		}
	}

	// Token: 0x17000818 RID: 2072
	// (get) Token: 0x06002995 RID: 10645 RVA: 0x000E30C0 File Offset: 0x000E12C0
	// (set) Token: 0x06002996 RID: 10646 RVA: 0x000E30E8 File Offset: 0x000E12E8
	public unsafe bool exportAudioWav
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_exportAudioWav);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_exportAudioWav)) = value;
		}
	}

	// Token: 0x17000819 RID: 2073
	// (get) Token: 0x06002997 RID: 10647 RVA: 0x000E310C File Offset: 0x000E130C
	// (set) Token: 0x06002998 RID: 10648 RVA: 0x000E3134 File Offset: 0x000E1334
	public unsafe bool isRenderingVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRenderingVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRenderingVideo)) = value;
		}
	}

	// Token: 0x1700081A RID: 2074
	// (get) Token: 0x06002999 RID: 10649 RVA: 0x000E3158 File Offset: 0x000E1358
	// (set) Token: 0x0600299A RID: 10650 RVA: 0x000E3180 File Offset: 0x000E1380
	public unsafe bool isRenderingAudio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRenderingAudio);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_isRenderingAudio)) = value;
		}
	}

	// Token: 0x1700081B RID: 2075
	// (get) Token: 0x0600299B RID: 10651 RVA: 0x000E31A4 File Offset: 0x000E13A4
	// (set) Token: 0x0600299C RID: 10652 RVA: 0x000E31CC File Offset: 0x000E13CC
	public unsafe bool ShowRenderPreview
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ShowRenderPreview);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ShowRenderPreview)) = value;
		}
	}

	// Token: 0x1700081C RID: 2076
	// (get) Token: 0x0600299D RID: 10653 RVA: 0x000E31F0 File Offset: 0x000E13F0
	// (set) Token: 0x0600299E RID: 10654 RVA: 0x000E3218 File Offset: 0x000E1418
	public unsafe bool MIDIEditorVideoOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIEditorVideoOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDIEditorVideoOn)) = value;
		}
	}

	// Token: 0x1700081D RID: 2077
	// (get) Token: 0x0600299F RID: 10655 RVA: 0x000E323C File Offset: 0x000E143C
	// (set) Token: 0x060029A0 RID: 10656 RVA: 0x000E3264 File Offset: 0x000E1464
	public unsafe bool VideoRendererEnabled
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoRendererEnabled);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoRendererEnabled)) = value;
		}
	}

	// Token: 0x1700081E RID: 2078
	// (get) Token: 0x060029A1 RID: 10657 RVA: 0x000E3288 File Offset: 0x000E1488
	// (set) Token: 0x060029A2 RID: 10658 RVA: 0x000E32B0 File Offset: 0x000E14B0
	public unsafe bool CameraViewOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraViewOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_CameraViewOn)) = value;
		}
	}

	// Token: 0x1700081F RID: 2079
	// (get) Token: 0x060029A3 RID: 10659 RVA: 0x000E32D4 File Offset: 0x000E14D4
	// (set) Token: 0x060029A4 RID: 10660 RVA: 0x000E32FD File Offset: 0x000E14FD
	public unsafe string AspectRatio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AspectRatio);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AspectRatio), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000820 RID: 2080
	// (get) Token: 0x060029A5 RID: 10661 RVA: 0x000E3324 File Offset: 0x000E1524
	// (set) Token: 0x060029A6 RID: 10662 RVA: 0x000E334D File Offset: 0x000E154D
	public unsafe string RenderAspectRatio
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderAspectRatio);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderAspectRatio), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000821 RID: 2081
	// (get) Token: 0x060029A7 RID: 10663 RVA: 0x000E3374 File Offset: 0x000E1574
	// (set) Token: 0x060029A8 RID: 10664 RVA: 0x000E339D File Offset: 0x000E159D
	public unsafe string Resolution
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Resolution);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Resolution), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000822 RID: 2082
	// (get) Token: 0x060029A9 RID: 10665 RVA: 0x000E33C4 File Offset: 0x000E15C4
	// (set) Token: 0x060029AA RID: 10666 RVA: 0x000E33EC File Offset: 0x000E15EC
	public unsafe bool useBackingScaleFactor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_useBackingScaleFactor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_useBackingScaleFactor)) = value;
		}
	}

	// Token: 0x17000823 RID: 2083
	// (get) Token: 0x060029AB RID: 10667 RVA: 0x000E3410 File Offset: 0x000E1610
	// (set) Token: 0x060029AC RID: 10668 RVA: 0x000E3438 File Offset: 0x000E1638
	public unsafe int Framerate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Framerate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Framerate)) = value;
		}
	}

	// Token: 0x17000824 RID: 2084
	// (get) Token: 0x060029AD RID: 10669 RVA: 0x000E345C File Offset: 0x000E165C
	// (set) Token: 0x060029AE RID: 10670 RVA: 0x000E3484 File Offset: 0x000E1684
	public unsafe bool perfectCaptureOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_perfectCaptureOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_perfectCaptureOn)) = value;
		}
	}

	// Token: 0x17000825 RID: 2085
	// (get) Token: 0x060029AF RID: 10671 RVA: 0x000E34A8 File Offset: 0x000E16A8
	// (set) Token: 0x060029B0 RID: 10672 RVA: 0x000E34D0 File Offset: 0x000E16D0
	public unsafe int RenderFramerate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderFramerate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderFramerate)) = value;
		}
	}

	// Token: 0x17000826 RID: 2086
	// (get) Token: 0x060029B1 RID: 10673 RVA: 0x000E34F4 File Offset: 0x000E16F4
	// (set) Token: 0x060029B2 RID: 10674 RVA: 0x000E351C File Offset: 0x000E171C
	public unsafe float currentFramerate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_currentFramerate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_currentFramerate)) = value;
		}
	}

	// Token: 0x17000827 RID: 2087
	// (get) Token: 0x060029B3 RID: 10675 RVA: 0x000E3540 File Offset: 0x000E1740
	// (set) Token: 0x060029B4 RID: 10676 RVA: 0x000E3569 File Offset: 0x000E1769
	public unsafe string VideoResolution
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoResolution);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoResolution), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000828 RID: 2088
	// (get) Token: 0x060029B5 RID: 10677 RVA: 0x000E3590 File Offset: 0x000E1790
	// (set) Token: 0x060029B6 RID: 10678 RVA: 0x000E35B8 File Offset: 0x000E17B8
	public unsafe int videoWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoWidth)) = value;
		}
	}

	// Token: 0x17000829 RID: 2089
	// (get) Token: 0x060029B7 RID: 10679 RVA: 0x000E35DC File Offset: 0x000E17DC
	// (set) Token: 0x060029B8 RID: 10680 RVA: 0x000E3604 File Offset: 0x000E1804
	public unsafe int videoHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_videoHeight)) = value;
		}
	}

	// Token: 0x1700082A RID: 2090
	// (get) Token: 0x060029B9 RID: 10681 RVA: 0x000E3628 File Offset: 0x000E1828
	// (set) Token: 0x060029BA RID: 10682 RVA: 0x000E3651 File Offset: 0x000E1851
	public unsafe string VideoQuality
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoQuality);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoQuality), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700082B RID: 2091
	// (get) Token: 0x060029BB RID: 10683 RVA: 0x000E3678 File Offset: 0x000E1878
	// (set) Token: 0x060029BC RID: 10684 RVA: 0x000E36A0 File Offset: 0x000E18A0
	public unsafe int VideoBitrate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoBitrate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoBitrate)) = value;
		}
	}

	// Token: 0x1700082C RID: 2092
	// (get) Token: 0x060029BD RID: 10685 RVA: 0x000E36C4 File Offset: 0x000E18C4
	// (set) Token: 0x060029BE RID: 10686 RVA: 0x000E36ED File Offset: 0x000E18ED
	public unsafe string RenderVideoCodec
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderVideoCodec);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderVideoCodec), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700082D RID: 2093
	// (get) Token: 0x060029BF RID: 10687 RVA: 0x000E3714 File Offset: 0x000E1914
	// (set) Token: 0x060029C0 RID: 10688 RVA: 0x000E373C File Offset: 0x000E193C
	public unsafe bool RenderTransparent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderTransparent);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderTransparent)) = value;
		}
	}

	// Token: 0x1700082E RID: 2094
	// (get) Token: 0x060029C1 RID: 10689 RVA: 0x000E3760 File Offset: 0x000E1960
	// (set) Token: 0x060029C2 RID: 10690 RVA: 0x000E3789 File Offset: 0x000E1989
	public unsafe string RenderAudioCodec
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderAudioCodec);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderAudioCodec), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700082F RID: 2095
	// (get) Token: 0x060029C3 RID: 10691 RVA: 0x000E37B0 File Offset: 0x000E19B0
	// (set) Token: 0x060029C4 RID: 10692 RVA: 0x000E37D9 File Offset: 0x000E19D9
	public unsafe string RenderExtension
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderExtension);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderExtension), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000830 RID: 2096
	// (get) Token: 0x060029C5 RID: 10693 RVA: 0x000E3800 File Offset: 0x000E1A00
	// (set) Token: 0x060029C6 RID: 10694 RVA: 0x000E3834 File Offset: 0x000E1A34
	public unsafe List<string> VideoCodecsMac
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCodecsMac);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCodecsMac), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000831 RID: 2097
	// (get) Token: 0x060029C7 RID: 10695 RVA: 0x000E385C File Offset: 0x000E1A5C
	// (set) Token: 0x060029C8 RID: 10696 RVA: 0x000E3890 File Offset: 0x000E1A90
	public unsafe List<string> VideoCodecsWindows
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCodecsWindows);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VideoCodecsWindows), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000832 RID: 2098
	// (get) Token: 0x060029C9 RID: 10697 RVA: 0x000E38B8 File Offset: 0x000E1AB8
	// (set) Token: 0x060029CA RID: 10698 RVA: 0x000E38EC File Offset: 0x000E1AEC
	public unsafe List<string> AudioCodecsMac
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioCodecsMac);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioCodecsMac), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000833 RID: 2099
	// (get) Token: 0x060029CB RID: 10699 RVA: 0x000E3914 File Offset: 0x000E1B14
	// (set) Token: 0x060029CC RID: 10700 RVA: 0x000E3948 File Offset: 0x000E1B48
	public unsafe List<string> AudioCodecsWindows
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioCodecsWindows);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AudioCodecsWindows), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000834 RID: 2100
	// (get) Token: 0x060029CD RID: 10701 RVA: 0x000E3970 File Offset: 0x000E1B70
	// (set) Token: 0x060029CE RID: 10702 RVA: 0x000E39A4 File Offset: 0x000E1BA4
	public unsafe List<string> RenderExtensionsMac
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderExtensionsMac);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderExtensionsMac), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000835 RID: 2101
	// (get) Token: 0x060029CF RID: 10703 RVA: 0x000E39CC File Offset: 0x000E1BCC
	// (set) Token: 0x060029D0 RID: 10704 RVA: 0x000E3A00 File Offset: 0x000E1C00
	public unsafe List<string> RenderExtensionsWindows
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderExtensionsWindows);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RenderExtensionsWindows), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000836 RID: 2102
	// (get) Token: 0x060029D1 RID: 10705 RVA: 0x000E3A28 File Offset: 0x000E1C28
	// (set) Token: 0x060029D2 RID: 10706 RVA: 0x000E3A50 File Offset: 0x000E1C50
	public unsafe bool NoteTextureOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureOn)) = value;
		}
	}

	// Token: 0x17000837 RID: 2103
	// (get) Token: 0x060029D3 RID: 10707 RVA: 0x000E3A74 File Offset: 0x000E1C74
	// (set) Token: 0x060029D4 RID: 10708 RVA: 0x000E3A9C File Offset: 0x000E1C9C
	public unsafe float NoteTextureOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureOpacity)) = value;
		}
	}

	// Token: 0x17000838 RID: 2104
	// (get) Token: 0x060029D5 RID: 10709 RVA: 0x000E3AC0 File Offset: 0x000E1CC0
	// (set) Token: 0x060029D6 RID: 10710 RVA: 0x000E3AE8 File Offset: 0x000E1CE8
	public unsafe float NoteTextureBlendColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureBlendColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureBlendColor)) = value;
		}
	}

	// Token: 0x17000839 RID: 2105
	// (get) Token: 0x060029D7 RID: 10711 RVA: 0x000E3B0C File Offset: 0x000E1D0C
	// (set) Token: 0x060029D8 RID: 10712 RVA: 0x000E3B34 File Offset: 0x000E1D34
	public unsafe float NoteTextureScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureScale)) = value;
		}
	}

	// Token: 0x1700083A RID: 2106
	// (get) Token: 0x060029D9 RID: 10713 RVA: 0x000E3B58 File Offset: 0x000E1D58
	// (set) Token: 0x060029DA RID: 10714 RVA: 0x000E3B80 File Offset: 0x000E1D80
	public unsafe float NoteTextureRotation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureRotation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureRotation)) = value;
		}
	}

	// Token: 0x1700083B RID: 2107
	// (get) Token: 0x060029DB RID: 10715 RVA: 0x000E3BA4 File Offset: 0x000E1DA4
	// (set) Token: 0x060029DC RID: 10716 RVA: 0x000E3BCC File Offset: 0x000E1DCC
	public unsafe float NoteTexturePositionTopBottom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTexturePositionTopBottom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTexturePositionTopBottom)) = value;
		}
	}

	// Token: 0x1700083C RID: 2108
	// (get) Token: 0x060029DD RID: 10717 RVA: 0x000E3BF0 File Offset: 0x000E1DF0
	// (set) Token: 0x060029DE RID: 10718 RVA: 0x000E3C18 File Offset: 0x000E1E18
	public unsafe float NoteTexturePositionLeftRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTexturePositionLeftRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTexturePositionLeftRight)) = value;
		}
	}

	// Token: 0x1700083D RID: 2109
	// (get) Token: 0x060029DF RID: 10719 RVA: 0x000E3C3C File Offset: 0x000E1E3C
	// (set) Token: 0x060029E0 RID: 10720 RVA: 0x000E3C64 File Offset: 0x000E1E64
	public unsafe float NoteTextureBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureBrightness)) = value;
		}
	}

	// Token: 0x1700083E RID: 2110
	// (get) Token: 0x060029E1 RID: 10721 RVA: 0x000E3C88 File Offset: 0x000E1E88
	// (set) Token: 0x060029E2 RID: 10722 RVA: 0x000E3CB0 File Offset: 0x000E1EB0
	public unsafe float NoteTextureContrast
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureContrast);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureContrast)) = value;
		}
	}

	// Token: 0x1700083F RID: 2111
	// (get) Token: 0x060029E3 RID: 10723 RVA: 0x000E3CD4 File Offset: 0x000E1ED4
	// (set) Token: 0x060029E4 RID: 10724 RVA: 0x000E3CFC File Offset: 0x000E1EFC
	public unsafe float NoteTextureHue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureHue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureHue)) = value;
		}
	}

	// Token: 0x17000840 RID: 2112
	// (get) Token: 0x060029E5 RID: 10725 RVA: 0x000E3D20 File Offset: 0x000E1F20
	// (set) Token: 0x060029E6 RID: 10726 RVA: 0x000E3D48 File Offset: 0x000E1F48
	public unsafe float NoteTextureSaturation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureSaturation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureSaturation)) = value;
		}
	}

	// Token: 0x17000841 RID: 2113
	// (get) Token: 0x060029E7 RID: 10727 RVA: 0x000E3D6C File Offset: 0x000E1F6C
	// (set) Token: 0x060029E8 RID: 10728 RVA: 0x000E3D94 File Offset: 0x000E1F94
	public unsafe bool NoteTextureMirroring
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureMirroring);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NoteTextureMirroring)) = value;
		}
	}

	// Token: 0x17000842 RID: 2114
	// (get) Token: 0x060029E9 RID: 10729 RVA: 0x000E3DB8 File Offset: 0x000E1FB8
	// (set) Token: 0x060029EA RID: 10730 RVA: 0x000E3DE0 File Offset: 0x000E1FE0
	public unsafe bool TextureMovesWithNotes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureMovesWithNotes);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureMovesWithNotes)) = value;
		}
	}

	// Token: 0x17000843 RID: 2115
	// (get) Token: 0x060029EB RID: 10731 RVA: 0x000E3E04 File Offset: 0x000E2004
	// (set) Token: 0x060029EC RID: 10732 RVA: 0x000E3E2C File Offset: 0x000E202C
	public unsafe bool RandomizeTexture
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomizeTexture);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomizeTexture)) = value;
		}
	}

	// Token: 0x17000844 RID: 2116
	// (get) Token: 0x060029ED RID: 10733 RVA: 0x000E3E50 File Offset: 0x000E2050
	// (set) Token: 0x060029EE RID: 10734 RVA: 0x000E3E79 File Offset: 0x000E2079
	public unsafe string TextureType
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureType);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureType), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000845 RID: 2117
	// (get) Token: 0x060029EF RID: 10735 RVA: 0x000E3EA0 File Offset: 0x000E20A0
	// (set) Token: 0x060029F0 RID: 10736 RVA: 0x000E3EC8 File Offset: 0x000E20C8
	public unsafe float TextureDensity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureDensity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureDensity)) = value;
		}
	}

	// Token: 0x17000846 RID: 2118
	// (get) Token: 0x060029F1 RID: 10737 RVA: 0x000E3EEC File Offset: 0x000E20EC
	// (set) Token: 0x060029F2 RID: 10738 RVA: 0x000E3F14 File Offset: 0x000E2114
	public unsafe float TextureSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureSpeed)) = value;
		}
	}

	// Token: 0x17000847 RID: 2119
	// (get) Token: 0x060029F3 RID: 10739 RVA: 0x000E3F38 File Offset: 0x000E2138
	// (set) Token: 0x060029F4 RID: 10740 RVA: 0x000E3F60 File Offset: 0x000E2160
	public unsafe float TextureClarity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureClarity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureClarity)) = value;
		}
	}

	// Token: 0x17000848 RID: 2120
	// (get) Token: 0x060029F5 RID: 10741 RVA: 0x000E3F84 File Offset: 0x000E2184
	// (set) Token: 0x060029F6 RID: 10742 RVA: 0x000E3FAC File Offset: 0x000E21AC
	public unsafe float TextureTransparency
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureTransparency);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureTransparency)) = value;
		}
	}

	// Token: 0x17000849 RID: 2121
	// (get) Token: 0x060029F7 RID: 10743 RVA: 0x000E3FD0 File Offset: 0x000E21D0
	// (set) Token: 0x060029F8 RID: 10744 RVA: 0x000E3FF9 File Offset: 0x000E21F9
	public unsafe string TextureQuality
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureQuality);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureQuality), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700084A RID: 2122
	// (get) Token: 0x060029F9 RID: 10745 RVA: 0x000E4020 File Offset: 0x000E2220
	// (set) Token: 0x060029FA RID: 10746 RVA: 0x000E4048 File Offset: 0x000E2248
	public unsafe bool TextureEmbossOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureEmbossOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureEmbossOn)) = value;
		}
	}

	// Token: 0x1700084B RID: 2123
	// (get) Token: 0x060029FB RID: 10747 RVA: 0x000E406C File Offset: 0x000E226C
	// (set) Token: 0x060029FC RID: 10748 RVA: 0x000E4094 File Offset: 0x000E2294
	public unsafe float TextureEmbossBlur
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureEmbossBlur);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureEmbossBlur)) = value;
		}
	}

	// Token: 0x1700084C RID: 2124
	// (get) Token: 0x060029FD RID: 10749 RVA: 0x000E40B8 File Offset: 0x000E22B8
	// (set) Token: 0x060029FE RID: 10750 RVA: 0x000E40E0 File Offset: 0x000E22E0
	public unsafe float TextureEmbossDepth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureEmbossDepth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureEmbossDepth)) = value;
		}
	}

	// Token: 0x1700084D RID: 2125
	// (get) Token: 0x060029FF RID: 10751 RVA: 0x000E4104 File Offset: 0x000E2304
	// (set) Token: 0x06002A00 RID: 10752 RVA: 0x000E412C File Offset: 0x000E232C
	public unsafe float TextureOriginalOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureOriginalOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureOriginalOpacity)) = value;
		}
	}

	// Token: 0x1700084E RID: 2126
	// (get) Token: 0x06002A01 RID: 10753 RVA: 0x000E4150 File Offset: 0x000E2350
	// (set) Token: 0x06002A02 RID: 10754 RVA: 0x000E4178 File Offset: 0x000E2378
	public unsafe bool TextureCutOutOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureCutOutOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureCutOutOn)) = value;
		}
	}

	// Token: 0x1700084F RID: 2127
	// (get) Token: 0x06002A03 RID: 10755 RVA: 0x000E419C File Offset: 0x000E239C
	// (set) Token: 0x06002A04 RID: 10756 RVA: 0x000E41C4 File Offset: 0x000E23C4
	public unsafe float TextureCutOutThreshold
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureCutOutThreshold);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureCutOutThreshold)) = value;
		}
	}

	// Token: 0x17000850 RID: 2128
	// (get) Token: 0x06002A05 RID: 10757 RVA: 0x000E41E8 File Offset: 0x000E23E8
	// (set) Token: 0x06002A06 RID: 10758 RVA: 0x000E4210 File Offset: 0x000E2410
	public unsafe float TextureCutOutOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureCutOutOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureCutOutOpacity)) = value;
		}
	}

	// Token: 0x17000851 RID: 2129
	// (get) Token: 0x06002A07 RID: 10759 RVA: 0x000E4234 File Offset: 0x000E2434
	// (set) Token: 0x06002A08 RID: 10760 RVA: 0x000E425C File Offset: 0x000E245C
	public unsafe bool TextureLight1On
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1On);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1On)) = value;
		}
	}

	// Token: 0x17000852 RID: 2130
	// (get) Token: 0x06002A09 RID: 10761 RVA: 0x000E4280 File Offset: 0x000E2480
	// (set) Token: 0x06002A0A RID: 10762 RVA: 0x000E42A8 File Offset: 0x000E24A8
	public unsafe float TextureLight1Intensity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1Intensity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1Intensity)) = value;
		}
	}

	// Token: 0x17000853 RID: 2131
	// (get) Token: 0x06002A0B RID: 10763 RVA: 0x000E42CC File Offset: 0x000E24CC
	// (set) Token: 0x06002A0C RID: 10764 RVA: 0x000E42F4 File Offset: 0x000E24F4
	public unsafe float TextureLight1AngleX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1AngleX);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1AngleX)) = value;
		}
	}

	// Token: 0x17000854 RID: 2132
	// (get) Token: 0x06002A0D RID: 10765 RVA: 0x000E4318 File Offset: 0x000E2518
	// (set) Token: 0x06002A0E RID: 10766 RVA: 0x000E4340 File Offset: 0x000E2540
	public unsafe float TextureLight1AngleY
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1AngleY);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight1AngleY)) = value;
		}
	}

	// Token: 0x17000855 RID: 2133
	// (get) Token: 0x06002A0F RID: 10767 RVA: 0x000E4364 File Offset: 0x000E2564
	// (set) Token: 0x06002A10 RID: 10768 RVA: 0x000E438C File Offset: 0x000E258C
	public unsafe bool TextureLight2On
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2On);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2On)) = value;
		}
	}

	// Token: 0x17000856 RID: 2134
	// (get) Token: 0x06002A11 RID: 10769 RVA: 0x000E43B0 File Offset: 0x000E25B0
	// (set) Token: 0x06002A12 RID: 10770 RVA: 0x000E43D8 File Offset: 0x000E25D8
	public unsafe float TextureLight2Intensity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2Intensity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2Intensity)) = value;
		}
	}

	// Token: 0x17000857 RID: 2135
	// (get) Token: 0x06002A13 RID: 10771 RVA: 0x000E43FC File Offset: 0x000E25FC
	// (set) Token: 0x06002A14 RID: 10772 RVA: 0x000E4424 File Offset: 0x000E2624
	public unsafe float TextureLight2AngleX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2AngleX);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2AngleX)) = value;
		}
	}

	// Token: 0x17000858 RID: 2136
	// (get) Token: 0x06002A15 RID: 10773 RVA: 0x000E4448 File Offset: 0x000E2648
	// (set) Token: 0x06002A16 RID: 10774 RVA: 0x000E4470 File Offset: 0x000E2670
	public unsafe float TextureLight2AngleY
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2AngleY);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLight2AngleY)) = value;
		}
	}

	// Token: 0x17000859 RID: 2137
	// (get) Token: 0x06002A17 RID: 10775 RVA: 0x000E4494 File Offset: 0x000E2694
	// (set) Token: 0x06002A18 RID: 10776 RVA: 0x000E44BC File Offset: 0x000E26BC
	public unsafe float TextureLightAmbient
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLightAmbient);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TextureLightAmbient)) = value;
		}
	}

	// Token: 0x1700085A RID: 2138
	// (get) Token: 0x06002A19 RID: 10777 RVA: 0x000E44E0 File Offset: 0x000E26E0
	// (set) Token: 0x06002A1A RID: 10778 RVA: 0x000E4508 File Offset: 0x000E2708
	public unsafe bool BackgroundImageOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageOn)) = value;
		}
	}

	// Token: 0x1700085B RID: 2139
	// (get) Token: 0x06002A1B RID: 10779 RVA: 0x000E452C File Offset: 0x000E272C
	// (set) Token: 0x06002A1C RID: 10780 RVA: 0x000E4554 File Offset: 0x000E2754
	public unsafe float BackgroundImageOpacity
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageOpacity);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageOpacity)) = value;
		}
	}

	// Token: 0x1700085C RID: 2140
	// (get) Token: 0x06002A1D RID: 10781 RVA: 0x000E4578 File Offset: 0x000E2778
	// (set) Token: 0x06002A1E RID: 10782 RVA: 0x000E45A0 File Offset: 0x000E27A0
	public unsafe float BackgroundImageScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageScale)) = value;
		}
	}

	// Token: 0x1700085D RID: 2141
	// (get) Token: 0x06002A1F RID: 10783 RVA: 0x000E45C4 File Offset: 0x000E27C4
	// (set) Token: 0x06002A20 RID: 10784 RVA: 0x000E45EC File Offset: 0x000E27EC
	public unsafe float BackgroundImageRotation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageRotation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageRotation)) = value;
		}
	}

	// Token: 0x1700085E RID: 2142
	// (get) Token: 0x06002A21 RID: 10785 RVA: 0x000E4610 File Offset: 0x000E2810
	// (set) Token: 0x06002A22 RID: 10786 RVA: 0x000E4638 File Offset: 0x000E2838
	public unsafe float BackgroundImagePositionTopBottom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImagePositionTopBottom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImagePositionTopBottom)) = value;
		}
	}

	// Token: 0x1700085F RID: 2143
	// (get) Token: 0x06002A23 RID: 10787 RVA: 0x000E465C File Offset: 0x000E285C
	// (set) Token: 0x06002A24 RID: 10788 RVA: 0x000E4684 File Offset: 0x000E2884
	public unsafe float BackgroundImagePositionLeftRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImagePositionLeftRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImagePositionLeftRight)) = value;
		}
	}

	// Token: 0x17000860 RID: 2144
	// (get) Token: 0x06002A25 RID: 10789 RVA: 0x000E46A8 File Offset: 0x000E28A8
	// (set) Token: 0x06002A26 RID: 10790 RVA: 0x000E46D0 File Offset: 0x000E28D0
	public unsafe float BackgroundImageBrightness
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageBrightness);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageBrightness)) = value;
		}
	}

	// Token: 0x17000861 RID: 2145
	// (get) Token: 0x06002A27 RID: 10791 RVA: 0x000E46F4 File Offset: 0x000E28F4
	// (set) Token: 0x06002A28 RID: 10792 RVA: 0x000E471C File Offset: 0x000E291C
	public unsafe float BackgroundImageContrast
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageContrast);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageContrast)) = value;
		}
	}

	// Token: 0x17000862 RID: 2146
	// (get) Token: 0x06002A29 RID: 10793 RVA: 0x000E4740 File Offset: 0x000E2940
	// (set) Token: 0x06002A2A RID: 10794 RVA: 0x000E4768 File Offset: 0x000E2968
	public unsafe float BackgroundImageHue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageHue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageHue)) = value;
		}
	}

	// Token: 0x17000863 RID: 2147
	// (get) Token: 0x06002A2B RID: 10795 RVA: 0x000E478C File Offset: 0x000E298C
	// (set) Token: 0x06002A2C RID: 10796 RVA: 0x000E47B4 File Offset: 0x000E29B4
	public unsafe float BackgroundImageSaturation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageSaturation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageSaturation)) = value;
		}
	}

	// Token: 0x17000864 RID: 2148
	// (get) Token: 0x06002A2D RID: 10797 RVA: 0x000E47D8 File Offset: 0x000E29D8
	// (set) Token: 0x06002A2E RID: 10798 RVA: 0x000E4800 File Offset: 0x000E2A00
	public unsafe float BackgroundImageCropTop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropTop);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropTop)) = value;
		}
	}

	// Token: 0x17000865 RID: 2149
	// (get) Token: 0x06002A2F RID: 10799 RVA: 0x000E4824 File Offset: 0x000E2A24
	// (set) Token: 0x06002A30 RID: 10800 RVA: 0x000E484C File Offset: 0x000E2A4C
	public unsafe float BackgroundImageCropBottom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropBottom);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropBottom)) = value;
		}
	}

	// Token: 0x17000866 RID: 2150
	// (get) Token: 0x06002A31 RID: 10801 RVA: 0x000E4870 File Offset: 0x000E2A70
	// (set) Token: 0x06002A32 RID: 10802 RVA: 0x000E4898 File Offset: 0x000E2A98
	public unsafe float BackgroundImageCropLeft
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropLeft);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropLeft)) = value;
		}
	}

	// Token: 0x17000867 RID: 2151
	// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000E48BC File Offset: 0x000E2ABC
	// (set) Token: 0x06002A34 RID: 10804 RVA: 0x000E48E4 File Offset: 0x000E2AE4
	public unsafe float BackgroundImageCropRight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropRight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackgroundImageCropRight)) = value;
		}
	}

	// Token: 0x17000868 RID: 2152
	// (get) Token: 0x06002A35 RID: 10805 RVA: 0x000E4908 File Offset: 0x000E2B08
	// (set) Token: 0x06002A36 RID: 10806 RVA: 0x000E4930 File Offset: 0x000E2B30
	public unsafe bool PerformanceVideoOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PerformanceVideoOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PerformanceVideoOn)) = value;
		}
	}

	// Token: 0x17000869 RID: 2153
	// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000E4954 File Offset: 0x000E2B54
	// (set) Token: 0x06002A38 RID: 10808 RVA: 0x000E497C File Offset: 0x000E2B7C
	public unsafe float saberPlaybackSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_saberPlaybackSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_saberPlaybackSpeed)) = value;
		}
	}

	// Token: 0x1700086A RID: 2154
	// (get) Token: 0x06002A39 RID: 10809 RVA: 0x000E49A0 File Offset: 0x000E2BA0
	// (set) Token: 0x06002A3A RID: 10810 RVA: 0x000E49C8 File Offset: 0x000E2BC8
	public unsafe float particleSimulationSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_particleSimulationSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_particleSimulationSpeed)) = value;
		}
	}

	// Token: 0x1700086B RID: 2155
	// (get) Token: 0x06002A3B RID: 10811 RVA: 0x000E49EC File Offset: 0x000E2BEC
	// (set) Token: 0x06002A3C RID: 10812 RVA: 0x000E4A15 File Offset: 0x000E2C15
	public unsafe string MIDISound
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDISound);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MIDISound), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700086C RID: 2156
	// (get) Token: 0x06002A3D RID: 10813 RVA: 0x000E4A3C File Offset: 0x000E2C3C
	// (set) Token: 0x06002A3E RID: 10814 RVA: 0x000E4A64 File Offset: 0x000E2C64
	public unsafe bool NotesOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NotesOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NotesOn)) = value;
		}
	}

	// Token: 0x1700086D RID: 2157
	// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000E4A88 File Offset: 0x000E2C88
	// (set) Token: 0x06002A40 RID: 10816 RVA: 0x000E4AB1 File Offset: 0x000E2CB1
	public unsafe string NotesPosition
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NotesPosition);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NotesPosition), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700086E RID: 2158
	// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000E4AD8 File Offset: 0x000E2CD8
	// (set) Token: 0x06002A42 RID: 10818 RVA: 0x000E4B01 File Offset: 0x000E2D01
	public unsafe string EditorColorMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorColorMode);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorColorMode), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700086F RID: 2159
	// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000E4B28 File Offset: 0x000E2D28
	// (set) Token: 0x06002A44 RID: 10820 RVA: 0x000E4B50 File Offset: 0x000E2D50
	public unsafe float EditorInterfacePosition
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorInterfacePosition);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorInterfacePosition)) = value;
		}
	}

	// Token: 0x17000870 RID: 2160
	// (get) Token: 0x06002A45 RID: 10821 RVA: 0x000E4B74 File Offset: 0x000E2D74
	// (set) Token: 0x06002A46 RID: 10822 RVA: 0x000E4B9C File Offset: 0x000E2D9C
	public unsafe bool visualizationPlaying
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_visualizationPlaying);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_visualizationPlaying)) = value;
		}
	}

	// Token: 0x17000871 RID: 2161
	// (get) Token: 0x06002A47 RID: 10823 RVA: 0x000E4BC0 File Offset: 0x000E2DC0
	// (set) Token: 0x06002A48 RID: 10824 RVA: 0x000E4BE8 File Offset: 0x000E2DE8
	public unsafe bool VisualizationWasPlaying
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VisualizationWasPlaying);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_VisualizationWasPlaying)) = value;
		}
	}

	// Token: 0x17000872 RID: 2162
	// (get) Token: 0x06002A49 RID: 10825 RVA: 0x000E4C0C File Offset: 0x000E2E0C
	// (set) Token: 0x06002A4A RID: 10826 RVA: 0x000E4C34 File Offset: 0x000E2E34
	public unsafe bool playing
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_playing);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_playing)) = value;
		}
	}

	// Token: 0x17000873 RID: 2163
	// (get) Token: 0x06002A4B RID: 10827 RVA: 0x000E4C58 File Offset: 0x000E2E58
	// (set) Token: 0x06002A4C RID: 10828 RVA: 0x000E4C80 File Offset: 0x000E2E80
	public unsafe bool wasPlaying
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_wasPlaying);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_wasPlaying)) = value;
		}
	}

	// Token: 0x17000874 RID: 2164
	// (get) Token: 0x06002A4D RID: 10829 RVA: 0x000E4CA4 File Offset: 0x000E2EA4
	// (set) Token: 0x06002A4E RID: 10830 RVA: 0x000E4CCC File Offset: 0x000E2ECC
	public unsafe bool continuePlayingStored
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_continuePlayingStored);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_continuePlayingStored)) = value;
		}
	}

	// Token: 0x17000875 RID: 2165
	// (get) Token: 0x06002A4F RID: 10831 RVA: 0x000E4CF0 File Offset: 0x000E2EF0
	// (set) Token: 0x06002A50 RID: 10832 RVA: 0x000E4D18 File Offset: 0x000E2F18
	public unsafe bool PlayExternalNotes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PlayExternalNotes);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PlayExternalNotes)) = value;
		}
	}

	// Token: 0x17000876 RID: 2166
	// (get) Token: 0x06002A51 RID: 10833 RVA: 0x000E4D3C File Offset: 0x000E2F3C
	// (set) Token: 0x06002A52 RID: 10834 RVA: 0x000E4D64 File Offset: 0x000E2F64
	public unsafe bool LowAChangesPiece
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LowAChangesPiece);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LowAChangesPiece)) = value;
		}
	}

	// Token: 0x17000877 RID: 2167
	// (get) Token: 0x06002A53 RID: 10835 RVA: 0x000E4D88 File Offset: 0x000E2F88
	// (set) Token: 0x06002A54 RID: 10836 RVA: 0x000E4DB0 File Offset: 0x000E2FB0
	public unsafe bool ClickChangesPiece
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ClickChangesPiece);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ClickChangesPiece)) = value;
		}
	}

	// Token: 0x17000878 RID: 2168
	// (get) Token: 0x06002A55 RID: 10837 RVA: 0x000E4DD4 File Offset: 0x000E2FD4
	// (set) Token: 0x06002A56 RID: 10838 RVA: 0x000E4E08 File Offset: 0x000E3008
	public unsafe Camera mainCamera
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_mainCamera);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_mainCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000879 RID: 2169
	// (get) Token: 0x06002A57 RID: 10839 RVA: 0x000E4E30 File Offset: 0x000E3030
	// (set) Token: 0x06002A58 RID: 10840 RVA: 0x000E4E64 File Offset: 0x000E3064
	public unsafe Camera overlayCamera
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_overlayCamera);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_overlayCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700087A RID: 2170
	// (get) Token: 0x06002A59 RID: 10841 RVA: 0x000E4E8C File Offset: 0x000E308C
	// (set) Token: 0x06002A5A RID: 10842 RVA: 0x000E4EC0 File Offset: 0x000E30C0
	public unsafe UniversalRendererData UniversalRenderDataMain
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UniversalRenderDataMain);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRendererData>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UniversalRenderDataMain), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700087B RID: 2171
	// (get) Token: 0x06002A5B RID: 10843 RVA: 0x000E4EE8 File Offset: 0x000E30E8
	// (set) Token: 0x06002A5C RID: 10844 RVA: 0x000E4F1C File Offset: 0x000E311C
	public unsafe UniversalRendererData UniversalRenderDataBloom
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UniversalRenderDataBloom);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRendererData>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UniversalRenderDataBloom), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700087C RID: 2172
	// (get) Token: 0x06002A5D RID: 10845 RVA: 0x000E4F44 File Offset: 0x000E3144
	// (set) Token: 0x06002A5E RID: 10846 RVA: 0x000E4F78 File Offset: 0x000E3178
	public unsafe GameObject ReflectorProbeObject
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ReflectorProbeObject);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ReflectorProbeObject), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700087D RID: 2173
	// (get) Token: 0x06002A5F RID: 10847 RVA: 0x000E4FA0 File Offset: 0x000E31A0
	// (set) Token: 0x06002A60 RID: 10848 RVA: 0x000E4FD4 File Offset: 0x000E31D4
	public unsafe Volume PostProcessingVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PostProcessingVolume);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Volume>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PostProcessingVolume), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700087E RID: 2174
	// (get) Token: 0x06002A61 RID: 10849 RVA: 0x000E4FFC File Offset: 0x000E31FC
	// (set) Token: 0x06002A62 RID: 10850 RVA: 0x000E5030 File Offset: 0x000E3230
	public unsafe BoxCollider EditorCollider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorCollider);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<BoxCollider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_EditorCollider), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700087F RID: 2175
	// (get) Token: 0x06002A63 RID: 10851 RVA: 0x000E5058 File Offset: 0x000E3258
	// (set) Token: 0x06002A64 RID: 10852 RVA: 0x000E508C File Offset: 0x000E328C
	public unsafe GameObject simpleIAPCanvas
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_simpleIAPCanvas);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_simpleIAPCanvas), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000880 RID: 2176
	// (get) Token: 0x06002A65 RID: 10853 RVA: 0x000E50B4 File Offset: 0x000E32B4
	// (set) Token: 0x06002A66 RID: 10854 RVA: 0x000E50DD File Offset: 0x000E32DD
	public unsafe string AppleEnvironment
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AppleEnvironment);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AppleEnvironment), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000881 RID: 2177
	// (get) Token: 0x06002A67 RID: 10855 RVA: 0x000E5104 File Offset: 0x000E3304
	// (set) Token: 0x06002A68 RID: 10856 RVA: 0x000E512C File Offset: 0x000E332C
	public unsafe bool testWindowsPurchases
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_testWindowsPurchases);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_testWindowsPurchases)) = value;
		}
	}

	// Token: 0x17000882 RID: 2178
	// (get) Token: 0x06002A69 RID: 10857 RVA: 0x000E5150 File Offset: 0x000E3350
	// (set) Token: 0x06002A6A RID: 10858 RVA: 0x000E5178 File Offset: 0x000E3378
	public unsafe bool testOneTimePurchases
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_testOneTimePurchases);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_testOneTimePurchases)) = value;
		}
	}

	// Token: 0x17000883 RID: 2179
	// (get) Token: 0x06002A6B RID: 10859 RVA: 0x000E519C File Offset: 0x000E339C
	// (set) Token: 0x06002A6C RID: 10860 RVA: 0x000E51C4 File Offset: 0x000E33C4
	public unsafe bool UsePabblyPurchases
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UsePabblyPurchases);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UsePabblyPurchases)) = value;
		}
	}

	// Token: 0x17000884 RID: 2180
	// (get) Token: 0x06002A6D RID: 10861 RVA: 0x000E51E8 File Offset: 0x000E33E8
	// (set) Token: 0x06002A6E RID: 10862 RVA: 0x000E5210 File Offset: 0x000E3410
	public unsafe bool UsePaypalPurchases
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UsePaypalPurchases);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UsePaypalPurchases)) = value;
		}
	}

	// Token: 0x17000885 RID: 2181
	// (get) Token: 0x06002A6F RID: 10863 RVA: 0x000E5234 File Offset: 0x000E3434
	// (set) Token: 0x06002A70 RID: 10864 RVA: 0x000E525C File Offset: 0x000E345C
	public unsafe bool unlockedBuild
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_unlockedBuild);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_unlockedBuild)) = value;
		}
	}

	// Token: 0x17000886 RID: 2182
	// (get) Token: 0x06002A71 RID: 10865 RVA: 0x000E5280 File Offset: 0x000E3480
	// (set) Token: 0x06002A72 RID: 10866 RVA: 0x000E52A8 File Offset: 0x000E34A8
	public unsafe bool screenshotBuild
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_screenshotBuild);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_screenshotBuild)) = value;
		}
	}

	// Token: 0x17000887 RID: 2183
	// (get) Token: 0x06002A73 RID: 10867 RVA: 0x000E52CC File Offset: 0x000E34CC
	// (set) Token: 0x06002A74 RID: 10868 RVA: 0x000E52F4 File Offset: 0x000E34F4
	public unsafe float screenshotAspect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_screenshotAspect);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_screenshotAspect)) = value;
		}
	}

	// Token: 0x17000888 RID: 2184
	// (get) Token: 0x06002A75 RID: 10869 RVA: 0x000E5318 File Offset: 0x000E3518
	// (set) Token: 0x06002A76 RID: 10870 RVA: 0x000E5340 File Offset: 0x000E3540
	public unsafe bool TutorialVideoBuild
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TutorialVideoBuild);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TutorialVideoBuild)) = value;
		}
	}

	// Token: 0x17000889 RID: 2185
	// (get) Token: 0x06002A77 RID: 10871 RVA: 0x000E5364 File Offset: 0x000E3564
	// (set) Token: 0x06002A78 RID: 10872 RVA: 0x000E5398 File Offset: 0x000E3598
	public unsafe SeeMusicSettingsSave AppPreferences
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AppPreferences);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SeeMusicSettingsSave>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_AppPreferences), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700088A RID: 2186
	// (get) Token: 0x06002A79 RID: 10873 RVA: 0x000E53C0 File Offset: 0x000E35C0
	// (set) Token: 0x06002A7A RID: 10874 RVA: 0x000E53F4 File Offset: 0x000E35F4
	public unsafe InternetReachabilityVerifier internetReachabilityVerifier
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_internetReachabilityVerifier);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<InternetReachabilityVerifier>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_internetReachabilityVerifier), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700088B RID: 2187
	// (get) Token: 0x06002A7B RID: 10875 RVA: 0x000E541C File Offset: 0x000E361C
	// (set) Token: 0x06002A7C RID: 10876 RVA: 0x000E5445 File Offset: 0x000E3645
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700088C RID: 2188
	// (get) Token: 0x06002A7D RID: 10877 RVA: 0x000E546C File Offset: 0x000E366C
	// (set) Token: 0x06002A7E RID: 10878 RVA: 0x000E5494 File Offset: 0x000E3694
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x1700088D RID: 2189
	// (get) Token: 0x06002A7F RID: 10879 RVA: 0x000E54B8 File Offset: 0x000E36B8
	// (set) Token: 0x06002A80 RID: 10880 RVA: 0x000E54E1 File Offset: 0x000E36E1
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700088E RID: 2190
	// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000E5508 File Offset: 0x000E3708
	// (set) Token: 0x06002A82 RID: 10882 RVA: 0x000E553C File Offset: 0x000E373C
	public unsafe UnityWebRequest field_Private_UnityWebRequest_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_UnityWebRequest_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_UnityWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700088F RID: 2191
	// (get) Token: 0x06002A83 RID: 10883 RVA: 0x000E5564 File Offset: 0x000E3764
	// (set) Token: 0x06002A84 RID: 10884 RVA: 0x000E558C File Offset: 0x000E378C
	public unsafe bool internetUnreachable
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_internetUnreachable);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_internetUnreachable)) = value;
		}
	}

	// Token: 0x17000890 RID: 2192
	// (get) Token: 0x06002A85 RID: 10885 RVA: 0x000E55B0 File Offset: 0x000E37B0
	// (set) Token: 0x06002A86 RID: 10886 RVA: 0x000E55D8 File Offset: 0x000E37D8
	public unsafe float unreachableTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_unreachableTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_unreachableTime)) = value;
		}
	}

	// Token: 0x17000891 RID: 2193
	// (get) Token: 0x06002A87 RID: 10887 RVA: 0x000E55FC File Offset: 0x000E37FC
	// (set) Token: 0x06002A88 RID: 10888 RVA: 0x000E5624 File Offset: 0x000E3824
	public unsafe float maxUnreachableTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_maxUnreachableTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_maxUnreachableTime)) = value;
		}
	}

	// Token: 0x17000892 RID: 2194
	// (get) Token: 0x06002A89 RID: 10889 RVA: 0x000E5648 File Offset: 0x000E3848
	// (set) Token: 0x06002A8A RID: 10890 RVA: 0x000E5670 File Offset: 0x000E3870
	public unsafe int unreachableChecks
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_unreachableChecks);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_unreachableChecks)) = value;
		}
	}

	// Token: 0x17000893 RID: 2195
	// (get) Token: 0x06002A8B RID: 10891 RVA: 0x000E5694 File Offset: 0x000E3894
	// (set) Token: 0x06002A8C RID: 10892 RVA: 0x000E56BC File Offset: 0x000E38BC
	public unsafe bool firstRun
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_firstRun);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_firstRun)) = value;
		}
	}

	// Token: 0x17000894 RID: 2196
	// (get) Token: 0x06002A8D RID: 10893 RVA: 0x000E56E0 File Offset: 0x000E38E0
	// (set) Token: 0x06002A8E RID: 10894 RVA: 0x000E5708 File Offset: 0x000E3908
	public unsafe bool parseInitialized
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_parseInitialized);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_parseInitialized)) = value;
		}
	}

	// Token: 0x17000895 RID: 2197
	// (get) Token: 0x06002A8F RID: 10895 RVA: 0x000E572C File Offset: 0x000E392C
	// (set) Token: 0x06002A90 RID: 10896 RVA: 0x000E5754 File Offset: 0x000E3954
	public unsafe bool sceneInitialized
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sceneInitialized);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_sceneInitialized)) = value;
		}
	}

	// Token: 0x17000896 RID: 2198
	// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000E5778 File Offset: 0x000E3978
	// (set) Token: 0x06002A92 RID: 10898 RVA: 0x000E57AC File Offset: 0x000E39AC
	public unsafe List<ObjectPublicStDJDFStFBCoGGStInIIUnique> versionInformation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_versionInformation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicStDJDFStFBCoGGStInIIUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_versionInformation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000897 RID: 2199
	// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000E57D4 File Offset: 0x000E39D4
	// (set) Token: 0x06002A94 RID: 10900 RVA: 0x000E57FC File Offset: 0x000E39FC
	public unsafe bool IsArduinoBuild
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_IsArduinoBuild);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_IsArduinoBuild)) = value;
		}
	}

	// Token: 0x17000898 RID: 2200
	// (get) Token: 0x06002A95 RID: 10901 RVA: 0x000E5820 File Offset: 0x000E3A20
	// (set) Token: 0x06002A96 RID: 10902 RVA: 0x000E5848 File Offset: 0x000E3A48
	public unsafe bool RecordDynamicColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordDynamicColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RecordDynamicColor)) = value;
		}
	}

	// Token: 0x17000899 RID: 2201
	// (get) Token: 0x06002A97 RID: 10903 RVA: 0x000E586C File Offset: 0x000E3A6C
	// (set) Token: 0x06002A98 RID: 10904 RVA: 0x000E5894 File Offset: 0x000E3A94
	public unsafe bool readDynamicColorFromPitchWheel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_readDynamicColorFromPitchWheel);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_readDynamicColorFromPitchWheel)) = value;
		}
	}

	// Token: 0x1700089A RID: 2202
	// (get) Token: 0x06002A99 RID: 10905 RVA: 0x000E58B8 File Offset: 0x000E3AB8
	// (set) Token: 0x06002A9A RID: 10906 RVA: 0x000E58E0 File Offset: 0x000E3AE0
	public unsafe bool LightsAboveAndBelow
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightsAboveAndBelow);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LightsAboveAndBelow)) = value;
		}
	}

	// Token: 0x1700089B RID: 2203
	// (get) Token: 0x06002A9B RID: 10907 RVA: 0x000E5904 File Offset: 0x000E3B04
	// (set) Token: 0x06002A9C RID: 10908 RVA: 0x000E592C File Offset: 0x000E3B2C
	public unsafe bool LimitDynamicSaturation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LimitDynamicSaturation);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_LimitDynamicSaturation)) = value;
		}
	}

	// Token: 0x1700089C RID: 2204
	// (get) Token: 0x06002A9D RID: 10909 RVA: 0x000E5950 File Offset: 0x000E3B50
	// (set) Token: 0x06002A9E RID: 10910 RVA: 0x000E5978 File Offset: 0x000E3B78
	public unsafe bool RandomChannelOut
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomChannelOut);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomChannelOut)) = value;
		}
	}

	// Token: 0x1700089D RID: 2205
	// (get) Token: 0x06002A9F RID: 10911 RVA: 0x000E599C File Offset: 0x000E3B9C
	// (set) Token: 0x06002AA0 RID: 10912 RVA: 0x000E59C4 File Offset: 0x000E3BC4
	public unsafe int RandomNumberOfChannels
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomNumberOfChannels);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_RandomNumberOfChannels)) = value;
		}
	}

	// Token: 0x1700089E RID: 2206
	// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x000E59E8 File Offset: 0x000E3BE8
	// (set) Token: 0x06002AA2 RID: 10914 RVA: 0x000E5A10 File Offset: 0x000E3C10
	public unsafe DateTime InstallDate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_InstallDate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_InstallDate)) = value;
		}
	}

	// Token: 0x1700089F RID: 2207
	// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x000E5A34 File Offset: 0x000E3C34
	// (set) Token: 0x06002AA4 RID: 10916 RVA: 0x000E5A5C File Offset: 0x000E3C5C
	public unsafe float NavigationPanelHeightDesktop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NavigationPanelHeightDesktop);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_NavigationPanelHeightDesktop)) = value;
		}
	}

	// Token: 0x170008A0 RID: 2208
	// (get) Token: 0x06002AA5 RID: 10917 RVA: 0x000E5A80 File Offset: 0x000E3C80
	// (set) Token: 0x06002AA6 RID: 10918 RVA: 0x000E5AA8 File Offset: 0x000E3CA8
	public unsafe float ButtonDesktopScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ButtonDesktopScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_ButtonDesktopScale)) = value;
		}
	}

	// Token: 0x170008A1 RID: 2209
	// (get) Token: 0x06002AA7 RID: 10919 RVA: 0x000E5ACC File Offset: 0x000E3CCC
	// (set) Token: 0x06002AA8 RID: 10920 RVA: 0x000E5AF4 File Offset: 0x000E3CF4
	public unsafe float BackButtonDesktopScale
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackButtonDesktopScale);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_BackButtonDesktopScale)) = value;
		}
	}

	// Token: 0x170008A2 RID: 2210
	// (get) Token: 0x06002AA9 RID: 10921 RVA: 0x000E5B18 File Offset: 0x000E3D18
	// (set) Token: 0x06002AAA RID: 10922 RVA: 0x000E5B40 File Offset: 0x000E3D40
	public unsafe bool TestMobileUI
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TestMobileUI);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_TestMobileUI)) = value;
		}
	}

	// Token: 0x170008A3 RID: 2211
	// (get) Token: 0x06002AAB RID: 10923 RVA: 0x000E5B64 File Offset: 0x000E3D64
	// (set) Token: 0x06002AAC RID: 10924 RVA: 0x000E5B8C File Offset: 0x000E3D8C
	public unsafe bool UseDesktopUI
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseDesktopUI);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UseDesktopUI)) = value;
		}
	}

	// Token: 0x170008A4 RID: 2212
	// (get) Token: 0x06002AAD RID: 10925 RVA: 0x000E5BB0 File Offset: 0x000E3DB0
	// (set) Token: 0x06002AAE RID: 10926 RVA: 0x000E5BD8 File Offset: 0x000E3DD8
	public unsafe bool MinimizeVisualOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MinimizeVisualOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MinimizeVisualOn)) = value;
		}
	}

	// Token: 0x170008A5 RID: 2213
	// (get) Token: 0x06002AAF RID: 10927 RVA: 0x000E5BFC File Offset: 0x000E3DFC
	// (set) Token: 0x06002AB0 RID: 10928 RVA: 0x000E5C25 File Offset: 0x000E3E25
	public unsafe string PresetCategory
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PresetCategory);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_PresetCategory), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170008A6 RID: 2214
	// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x000E5C4C File Offset: 0x000E3E4C
	// (set) Token: 0x06002AB2 RID: 10930 RVA: 0x000E5C74 File Offset: 0x000E3E74
	public unsafe bool stop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_stop);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_stop)) = value;
		}
	}

	// Token: 0x170008A7 RID: 2215
	// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x000E5C98 File Offset: 0x000E3E98
	// (set) Token: 0x06002AB4 RID: 10932 RVA: 0x000E5CC0 File Offset: 0x000E3EC0
	public unsafe float SettingsPanelWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SettingsPanelWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SettingsPanelWidth)) = value;
		}
	}

	// Token: 0x170008A8 RID: 2216
	// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x000E5CE4 File Offset: 0x000E3EE4
	// (set) Token: 0x06002AB6 RID: 10934 RVA: 0x000E5D0C File Offset: 0x000E3F0C
	public unsafe float SettingsPanelRightWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SettingsPanelRightWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_SettingsPanelRightWidth)) = value;
		}
	}

	// Token: 0x170008A9 RID: 2217
	// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x000E5D30 File Offset: 0x000E3F30
	// (set) Token: 0x06002AB8 RID: 10936 RVA: 0x000E5D64 File Offset: 0x000E3F64
	public unsafe SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique field_Private_MulticastDelegateNPublicSealedVoInInUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoInInUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoInInUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170008AA RID: 2218
	// (get) Token: 0x06002AB9 RID: 10937 RVA: 0x000E5D8C File Offset: 0x000E3F8C
	// (set) Token: 0x06002ABA RID: 10938 RVA: 0x000E5DB4 File Offset: 0x000E3FB4
	public unsafe Vector2 field_Private_Vector2_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Vector2_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
		}
	}

	// Token: 0x170008AB RID: 2219
	// (get) Token: 0x06002ABB RID: 10939 RVA: 0x000E5DD8 File Offset: 0x000E3FD8
	// (set) Token: 0x06002ABC RID: 10940 RVA: 0x000E5E00 File Offset: 0x000E4000
	public unsafe float cameraSizeScaler
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_cameraSizeScaler);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_cameraSizeScaler)) = value;
		}
	}

	// Token: 0x170008AC RID: 2220
	// (get) Token: 0x06002ABD RID: 10941 RVA: 0x000E5E24 File Offset: 0x000E4024
	// (set) Token: 0x06002ABE RID: 10942 RVA: 0x000E5E4C File Offset: 0x000E404C
	public unsafe float MaxEditorSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MaxEditorSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_MaxEditorSpeed)) = value;
		}
	}

	// Token: 0x170008AD RID: 2221
	// (get) Token: 0x06002ABF RID: 10943 RVA: 0x000E5E70 File Offset: 0x000E4070
	// (set) Token: 0x06002AC0 RID: 10944 RVA: 0x000E5E99 File Offset: 0x000E4099
	public unsafe string Scheme
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Scheme);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_Scheme), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170008AE RID: 2222
	// (get) Token: 0x06002AC1 RID: 10945 RVA: 0x000E5EC0 File Offset: 0x000E40C0
	// (set) Token: 0x06002AC2 RID: 10946 RVA: 0x000E5EE9 File Offset: 0x000E40E9
	public unsafe string UniquePath
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UniquePath);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.NativeFieldInfoPtr_UniquePath), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04001FEE RID: 8174
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_SceneSingleton_0;

	// Token: 0x04001FEF RID: 8175
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_SceneSingleton_1;

	// Token: 0x04001FF0 RID: 8176
	private static readonly IntPtr NativeFieldInfoPtr_Account;

	// Token: 0x04001FF1 RID: 8177
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x04001FF2 RID: 8178
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x04001FF3 RID: 8179
	private static readonly IntPtr NativeFieldInfoPtr_NoteAnimation;

	// Token: 0x04001FF4 RID: 8180
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x04001FF5 RID: 8181
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAnimation;

	// Token: 0x04001FF6 RID: 8182
	private static readonly IntPtr NativeFieldInfoPtr_NoteOperations;

	// Token: 0x04001FF7 RID: 8183
	private static readonly IntPtr NativeFieldInfoPtr_Preferences;

	// Token: 0x04001FF8 RID: 8184
	private static readonly IntPtr NativeFieldInfoPtr_versionNotes;

	// Token: 0x04001FF9 RID: 8185
	private static readonly IntPtr NativeFieldInfoPtr_appVersion;

	// Token: 0x04001FFA RID: 8186
	private static readonly IntPtr NativeFieldInfoPtr_mostRecentVersion;

	// Token: 0x04001FFB RID: 8187
	private static readonly IntPtr NativeFieldInfoPtr_updateAvailable;

	// Token: 0x04001FFC RID: 8188
	private static readonly IntPtr NativeFieldInfoPtr_TooltipsOn;

	// Token: 0x04001FFD RID: 8189
	private static readonly IntPtr NativeFieldInfoPtr_RenderedVideos;

	// Token: 0x04001FFE RID: 8190
	private static readonly IntPtr NativeFieldInfoPtr_hasAskedForReview;

	// Token: 0x04001FFF RID: 8191
	private static readonly IntPtr NativeFieldInfoPtr_AppRater;

	// Token: 0x04002000 RID: 8192
	private static readonly IntPtr NativeFieldInfoPtr_VFXEmittersOn;

	// Token: 0x04002001 RID: 8193
	private static readonly IntPtr NativeFieldInfoPtr_PerlinTurbulenceOn;

	// Token: 0x04002002 RID: 8194
	private static readonly IntPtr NativeFieldInfoPtr_VFXSaberOn;

	// Token: 0x04002003 RID: 8195
	private static readonly IntPtr NativeFieldInfoPtr_AnimationSpeed;

	// Token: 0x04002004 RID: 8196
	private static readonly IntPtr NativeFieldInfoPtr_animationSpeedFactor;

	// Token: 0x04002005 RID: 8197
	private static readonly IntPtr NativeFieldInfoPtr_physicalAnimationSpeed;

	// Token: 0x04002006 RID: 8198
	private static readonly IntPtr NativeFieldInfoPtr_EditorZoom;

	// Token: 0x04002007 RID: 8199
	private static readonly IntPtr NativeFieldInfoPtr_purchaser;

	// Token: 0x04002008 RID: 8200
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x04002009 RID: 8201
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x0400200A RID: 8202
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

	// Token: 0x0400200B RID: 8203
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

	// Token: 0x0400200C RID: 8204
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

	// Token: 0x0400200D RID: 8205
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Single_0;

	// Token: 0x0400200E RID: 8206
	private static readonly IntPtr NativeFieldInfoPtr_sceneWidth;

	// Token: 0x0400200F RID: 8207
	private static readonly IntPtr NativeFieldInfoPtr_sceneHeight;

	// Token: 0x04002010 RID: 8208
	private static readonly IntPtr NativeFieldInfoPtr_VisualizationAspectRatio;

	// Token: 0x04002011 RID: 8209
	private static readonly IntPtr NativeFieldInfoPtr_animationWidth;

	// Token: 0x04002012 RID: 8210
	private static readonly IntPtr NativeFieldInfoPtr_animationHeight;

	// Token: 0x04002013 RID: 8211
	private static readonly IntPtr NativeFieldInfoPtr_animationAspect;

	// Token: 0x04002014 RID: 8212
	private static readonly IntPtr NativeFieldInfoPtr_RenderEndPadding;

	// Token: 0x04002015 RID: 8213
	private static readonly IntPtr NativeFieldInfoPtr_pianoRollDelay;

	// Token: 0x04002016 RID: 8214
	private static readonly IntPtr NativeFieldInfoPtr_PianoRollDistanceBuffer;

	// Token: 0x04002017 RID: 8215
	private static readonly IntPtr NativeFieldInfoPtr_PianoRollBuffer;

	// Token: 0x04002018 RID: 8216
	private static readonly IntPtr NativeFieldInfoPtr_MIDIStartTimeBuffer;

	// Token: 0x04002019 RID: 8217
	private static readonly IntPtr NativeFieldInfoPtr_keyboardWidth;

	// Token: 0x0400201A RID: 8218
	private static readonly IntPtr NativeFieldInfoPtr_keyboardHeight;

	// Token: 0x0400201B RID: 8219
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardPosition;

	// Token: 0x0400201C RID: 8220
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardHorizontalOffset;

	// Token: 0x0400201D RID: 8221
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardScale;

	// Token: 0x0400201E RID: 8222
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardOpacity;

	// Token: 0x0400201F RID: 8223
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardBaseOpacity;

	// Token: 0x04002020 RID: 8224
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardBrightness;

	// Token: 0x04002021 RID: 8225
	private static readonly IntPtr NativeFieldInfoPtr_BloomAffectsKeyboard;

	// Token: 0x04002022 RID: 8226
	private static readonly IntPtr NativeFieldInfoPtr_ParticleOpacity;

	// Token: 0x04002023 RID: 8227
	private static readonly IntPtr NativeFieldInfoPtr_ParticleLifetime;

	// Token: 0x04002024 RID: 8228
	private static readonly IntPtr NativeFieldInfoPtr_ParticleBrightness;

	// Token: 0x04002025 RID: 8229
	private static readonly IntPtr NativeFieldInfoPtr_ParticleCount;

	// Token: 0x04002026 RID: 8230
	private static readonly IntPtr NativeFieldInfoPtr_ParticleSmokeCount;

	// Token: 0x04002027 RID: 8231
	private static readonly IntPtr NativeFieldInfoPtr_ParticleStreakletCount;

	// Token: 0x04002028 RID: 8232
	private static readonly IntPtr NativeFieldInfoPtr_ParticleSize;

	// Token: 0x04002029 RID: 8233
	private static readonly IntPtr NativeFieldInfoPtr_ParticleSpeed;

	// Token: 0x0400202A RID: 8234
	private static readonly IntPtr NativeFieldInfoPtr_ParticleTurbulence;

	// Token: 0x0400202B RID: 8235
	private static readonly IntPtr NativeFieldInfoPtr_TurbulenceX;

	// Token: 0x0400202C RID: 8236
	private static readonly IntPtr NativeFieldInfoPtr_TurbulenceY;

	// Token: 0x0400202D RID: 8237
	private static readonly IntPtr NativeFieldInfoPtr_TurbulenceZ;

	// Token: 0x0400202E RID: 8238
	private static readonly IntPtr NativeFieldInfoPtr_TurbulenceOctaves;

	// Token: 0x0400202F RID: 8239
	private static readonly IntPtr NativeFieldInfoPtr_OctaveScale;

	// Token: 0x04002030 RID: 8240
	private static readonly IntPtr NativeFieldInfoPtr_OctaveMultiplier;

	// Token: 0x04002031 RID: 8241
	private static readonly IntPtr NativeFieldInfoPtr_StreakletTurbulence;

	// Token: 0x04002032 RID: 8242
	private static readonly IntPtr NativeFieldInfoPtr_TurbulenceFrequency;

	// Token: 0x04002033 RID: 8243
	private static readonly IntPtr NativeFieldInfoPtr_EvolutionSpeed;

	// Token: 0x04002034 RID: 8244
	private static readonly IntPtr NativeFieldInfoPtr_ParticleSpread;

	// Token: 0x04002035 RID: 8245
	private static readonly IntPtr NativeFieldInfoPtr_EmitterWidth;

	// Token: 0x04002036 RID: 8246
	private static readonly IntPtr NativeFieldInfoPtr_ParticleTwirl;

	// Token: 0x04002037 RID: 8247
	private static readonly IntPtr NativeFieldInfoPtr_TwirlVariance;

	// Token: 0x04002038 RID: 8248
	private static readonly IntPtr NativeFieldInfoPtr_TurbulenceMovesWith;

	// Token: 0x04002039 RID: 8249
	private static readonly IntPtr NativeFieldInfoPtr_MotionTrailOn;

	// Token: 0x0400203A RID: 8250
	private static readonly IntPtr NativeFieldInfoPtr_LaunchSpeed;

	// Token: 0x0400203B RID: 8251
	private static readonly IntPtr NativeFieldInfoPtr_RandomizeDirection;

	// Token: 0x0400203C RID: 8252
	private static readonly IntPtr NativeFieldInfoPtr_RandomizeSpeed;

	// Token: 0x0400203D RID: 8253
	private static readonly IntPtr NativeFieldInfoPtr_AirFriction;

	// Token: 0x0400203E RID: 8254
	private static readonly IntPtr NativeFieldInfoPtr_GravityCurl;

	// Token: 0x0400203F RID: 8255
	private static readonly IntPtr NativeFieldInfoPtr_ParticleRaysOn;

	// Token: 0x04002040 RID: 8256
	private static readonly IntPtr NativeFieldInfoPtr_ParticleRayLength;

	// Token: 0x04002041 RID: 8257
	private static readonly IntPtr NativeFieldInfoPtr_ParticleRayOpacity;

	// Token: 0x04002042 RID: 8258
	private static readonly IntPtr NativeFieldInfoPtr_ParticleRayAngle;

	// Token: 0x04002043 RID: 8259
	private static readonly IntPtr NativeFieldInfoPtr_ParticleRaySpread;

	// Token: 0x04002044 RID: 8260
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAlphaFactor;

	// Token: 0x04002045 RID: 8261
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAdditiveFactor;

	// Token: 0x04002046 RID: 8262
	private static readonly IntPtr NativeFieldInfoPtr_FireOpacity;

	// Token: 0x04002047 RID: 8263
	private static readonly IntPtr NativeFieldInfoPtr_FireScale;

	// Token: 0x04002048 RID: 8264
	private static readonly IntPtr NativeFieldInfoPtr_SmokeOpacity;

	// Token: 0x04002049 RID: 8265
	private static readonly IntPtr NativeFieldInfoPtr_StreakletLifetime;

	// Token: 0x0400204A RID: 8266
	private static readonly IntPtr NativeFieldInfoPtr_StreakletWidth;

	// Token: 0x0400204B RID: 8267
	private static readonly IntPtr NativeFieldInfoPtr_StreakletOpacity;

	// Token: 0x0400204C RID: 8268
	private static readonly IntPtr NativeFieldInfoPtr_StreakletSpeed;

	// Token: 0x0400204D RID: 8269
	private static readonly IntPtr NativeFieldInfoPtr_SaberType;

	// Token: 0x0400204E RID: 8270
	private static readonly IntPtr NativeFieldInfoPtr_SaberBrightness;

	// Token: 0x0400204F RID: 8271
	private static readonly IntPtr NativeFieldInfoPtr_SaberBrightnessColor;

	// Token: 0x04002050 RID: 8272
	private static readonly IntPtr NativeFieldInfoPtr_SaberOpacity;

	// Token: 0x04002051 RID: 8273
	private static readonly IntPtr NativeFieldInfoPtr_SaberSpeed;

	// Token: 0x04002052 RID: 8274
	private static readonly IntPtr NativeFieldInfoPtr_SaberThreshold;

	// Token: 0x04002053 RID: 8275
	private static readonly IntPtr NativeFieldInfoPtr_SaberSoftness;

	// Token: 0x04002054 RID: 8276
	private static readonly IntPtr NativeFieldInfoPtr_SaberBlendFactor;

	// Token: 0x04002055 RID: 8277
	private static readonly IntPtr NativeFieldInfoPtr_SaberCoreWidth;

	// Token: 0x04002056 RID: 8278
	private static readonly IntPtr NativeFieldInfoPtr_SaberCoreOpacity;

	// Token: 0x04002057 RID: 8279
	private static readonly IntPtr NativeFieldInfoPtr_SaberWindSpeed;

	// Token: 0x04002058 RID: 8280
	private static readonly IntPtr NativeFieldInfoPtr_SaberEvolutionSpeed;

	// Token: 0x04002059 RID: 8281
	private static readonly IntPtr NativeFieldInfoPtr_SaberDistortion;

	// Token: 0x0400205A RID: 8282
	private static readonly IntPtr NativeFieldInfoPtr_SaberDistortionFrequency;

	// Token: 0x0400205B RID: 8283
	private static readonly IntPtr NativeFieldInfoPtr_SaberStaticDistortion;

	// Token: 0x0400205C RID: 8284
	private static readonly IntPtr NativeFieldInfoPtr_SaberStaticFrequency;

	// Token: 0x0400205D RID: 8285
	private static readonly IntPtr NativeFieldInfoPtr_SaberStaticHeight;

	// Token: 0x0400205E RID: 8286
	private static readonly IntPtr NativeFieldInfoPtr_SaberStaticOpacity;

	// Token: 0x0400205F RID: 8287
	private static readonly IntPtr NativeFieldInfoPtr_MIDIFile;

	// Token: 0x04002060 RID: 8288
	private static readonly IntPtr NativeFieldInfoPtr_AudioFile;

	// Token: 0x04002061 RID: 8289
	private static readonly IntPtr NativeFieldInfoPtr_VideoFile;

	// Token: 0x04002062 RID: 8290
	private static readonly IntPtr NativeFieldInfoPtr_VideoLoadRequest;

	// Token: 0x04002063 RID: 8291
	private static readonly IntPtr NativeFieldInfoPtr_SaberLoadRequest;

	// Token: 0x04002064 RID: 8292
	private static readonly IntPtr NativeFieldInfoPtr_TextureLoadRequest;

	// Token: 0x04002065 RID: 8293
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundLoadRequest;

	// Token: 0x04002066 RID: 8294
	private static readonly IntPtr NativeFieldInfoPtr_LoadVideoUnity;

	// Token: 0x04002067 RID: 8295
	private static readonly IntPtr NativeFieldInfoPtr_LoadSaberUnity;

	// Token: 0x04002068 RID: 8296
	private static readonly IntPtr NativeFieldInfoPtr_LoadTextureUnity;

	// Token: 0x04002069 RID: 8297
	private static readonly IntPtr NativeFieldInfoPtr_LoadBackgroundUnity;

	// Token: 0x0400206A RID: 8298
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureFile;

	// Token: 0x0400206B RID: 8299
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundFile;

	// Token: 0x0400206C RID: 8300
	private static readonly IntPtr NativeFieldInfoPtr_TempoOverrideOn;

	// Token: 0x0400206D RID: 8301
	private static readonly IntPtr NativeFieldInfoPtr_TempoBPM;

	// Token: 0x0400206E RID: 8302
	private static readonly IntPtr NativeFieldInfoPtr_CameraOpacity;

	// Token: 0x0400206F RID: 8303
	private static readonly IntPtr NativeFieldInfoPtr_CameraScale;

	// Token: 0x04002070 RID: 8304
	private static readonly IntPtr NativeFieldInfoPtr_CameraRotation;

	// Token: 0x04002071 RID: 8305
	private static readonly IntPtr NativeFieldInfoPtr_CameraDistortion;

	// Token: 0x04002072 RID: 8306
	private static readonly IntPtr NativeFieldInfoPtr_CameraCropTop;

	// Token: 0x04002073 RID: 8307
	private static readonly IntPtr NativeFieldInfoPtr_CameraCropBottom;

	// Token: 0x04002074 RID: 8308
	private static readonly IntPtr NativeFieldInfoPtr_CameraCropLeft;

	// Token: 0x04002075 RID: 8309
	private static readonly IntPtr NativeFieldInfoPtr_CameraCropRight;

	// Token: 0x04002076 RID: 8310
	private static readonly IntPtr NativeFieldInfoPtr_CameraPositionTopBottom;

	// Token: 0x04002077 RID: 8311
	private static readonly IntPtr NativeFieldInfoPtr_CameraPositionLeftRight;

	// Token: 0x04002078 RID: 8312
	private static readonly IntPtr NativeFieldInfoPtr_CameraBrightness;

	// Token: 0x04002079 RID: 8313
	private static readonly IntPtr NativeFieldInfoPtr_CameraContrast;

	// Token: 0x0400207A RID: 8314
	private static readonly IntPtr NativeFieldInfoPtr_CameraHue;

	// Token: 0x0400207B RID: 8315
	private static readonly IntPtr NativeFieldInfoPtr_CameraSaturation;

	// Token: 0x0400207C RID: 8316
	private static readonly IntPtr NativeFieldInfoPtr_CameraExposureBias;

	// Token: 0x0400207D RID: 8317
	private static readonly IntPtr NativeFieldInfoPtr_CameraExposureMode;

	// Token: 0x0400207E RID: 8318
	private static readonly IntPtr NativeFieldInfoPtr_CameraZoom;

	// Token: 0x0400207F RID: 8319
	private static readonly IntPtr NativeFieldInfoPtr_CameraOrder;

	// Token: 0x04002080 RID: 8320
	private static readonly IntPtr NativeFieldInfoPtr_CameraFramework;

	// Token: 0x04002081 RID: 8321
	private static readonly IntPtr NativeFieldInfoPtr_CameraResolution;

	// Token: 0x04002082 RID: 8322
	private static readonly IntPtr NativeFieldInfoPtr_CameraFramerate;

	// Token: 0x04002083 RID: 8323
	private static readonly IntPtr NativeFieldInfoPtr_Keyboard3DOn;

	// Token: 0x04002084 RID: 8324
	private static readonly IntPtr NativeFieldInfoPtr_videoAudioRenderTimeOffset;

	// Token: 0x04002085 RID: 8325
	private static readonly IntPtr NativeFieldInfoPtr_SyncWindowLength;

	// Token: 0x04002086 RID: 8326
	private static readonly IntPtr NativeFieldInfoPtr_AutoSyncThreshold;

	// Token: 0x04002087 RID: 8327
	private static readonly IntPtr NativeFieldInfoPtr_SyncerOpen;

	// Token: 0x04002088 RID: 8328
	private static readonly IntPtr NativeFieldInfoPtr_VideoWaveformClip;

	// Token: 0x04002089 RID: 8329
	private static readonly IntPtr NativeFieldInfoPtr_VideoWaveformSamples;

	// Token: 0x0400208A RID: 8330
	private static readonly IntPtr NativeFieldInfoPtr_AudioWaveformSamples;

	// Token: 0x0400208B RID: 8331
	private static readonly IntPtr NativeFieldInfoPtr_VideoSoundOn;

	// Token: 0x0400208C RID: 8332
	private static readonly IntPtr NativeFieldInfoPtr_VideoOpacity;

	// Token: 0x0400208D RID: 8333
	private static readonly IntPtr NativeFieldInfoPtr_VideoScale;

	// Token: 0x0400208E RID: 8334
	private static readonly IntPtr NativeFieldInfoPtr_VideoRotation;

	// Token: 0x0400208F RID: 8335
	private static readonly IntPtr NativeFieldInfoPtr_VideoDistortion;

	// Token: 0x04002090 RID: 8336
	private static readonly IntPtr NativeFieldInfoPtr_VideoCropTop;

	// Token: 0x04002091 RID: 8337
	private static readonly IntPtr NativeFieldInfoPtr_VideoCropBottom;

	// Token: 0x04002092 RID: 8338
	private static readonly IntPtr NativeFieldInfoPtr_VideoCropLeft;

	// Token: 0x04002093 RID: 8339
	private static readonly IntPtr NativeFieldInfoPtr_VideoCropRight;

	// Token: 0x04002094 RID: 8340
	private static readonly IntPtr NativeFieldInfoPtr_VideoBrightness;

	// Token: 0x04002095 RID: 8341
	private static readonly IntPtr NativeFieldInfoPtr_VideoContrast;

	// Token: 0x04002096 RID: 8342
	private static readonly IntPtr NativeFieldInfoPtr_VideoHue;

	// Token: 0x04002097 RID: 8343
	private static readonly IntPtr NativeFieldInfoPtr_VideoSaturation;

	// Token: 0x04002098 RID: 8344
	private static readonly IntPtr NativeFieldInfoPtr_VideoTransformBoxOn;

	// Token: 0x04002099 RID: 8345
	private static readonly IntPtr NativeFieldInfoPtr_AlignGuideOn;

	// Token: 0x0400209A RID: 8346
	private static readonly IntPtr NativeFieldInfoPtr_VideoPositionTopBottom;

	// Token: 0x0400209B RID: 8347
	private static readonly IntPtr NativeFieldInfoPtr_VideoPositionLeftRight;

	// Token: 0x0400209C RID: 8348
	private static readonly IntPtr NativeFieldInfoPtr_videoTimeSmallOffset;

	// Token: 0x0400209D RID: 8349
	private static readonly IntPtr NativeFieldInfoPtr_videoTimeLargeOffset;

	// Token: 0x0400209E RID: 8350
	private static readonly IntPtr NativeFieldInfoPtr_VideoTimeOffset;

	// Token: 0x0400209F RID: 8351
	private static readonly IntPtr NativeFieldInfoPtr_audioTimeSmallOffset;

	// Token: 0x040020A0 RID: 8352
	private static readonly IntPtr NativeFieldInfoPtr_audioTimeLargeOffset;

	// Token: 0x040020A1 RID: 8353
	private static readonly IntPtr NativeFieldInfoPtr_AudioTimeOffset;

	// Token: 0x040020A2 RID: 8354
	private static readonly IntPtr NativeFieldInfoPtr_MIDIReverbTime;

	// Token: 0x040020A3 RID: 8355
	private static readonly IntPtr NativeFieldInfoPtr_MIDIReverbMix;

	// Token: 0x040020A4 RID: 8356
	private static readonly IntPtr NativeFieldInfoPtr_saveFilesList;

	// Token: 0x040020A5 RID: 8357
	private static readonly IntPtr NativeFieldInfoPtr_sampleSaveFiles;

	// Token: 0x040020A6 RID: 8358
	private static readonly IntPtr NativeFieldInfoPtr_pieceNamesList;

	// Token: 0x040020A7 RID: 8359
	private static readonly IntPtr NativeFieldInfoPtr_piecesList;

	// Token: 0x040020A8 RID: 8360
	private static readonly IntPtr NativeFieldInfoPtr_selectedSaveIndex;

	// Token: 0x040020A9 RID: 8361
	private static readonly IntPtr NativeFieldInfoPtr_selectedPieceIndex;

	// Token: 0x040020AA RID: 8362
	private static readonly IntPtr NativeFieldInfoPtr_Title;

	// Token: 0x040020AB RID: 8363
	private static readonly IntPtr NativeFieldInfoPtr_Composer;

	// Token: 0x040020AC RID: 8364
	private static readonly IntPtr NativeFieldInfoPtr_LoadSamplePieces;

	// Token: 0x040020AD RID: 8365
	private static readonly IntPtr NativeFieldInfoPtr_ShowWelcomeAtLaunch;

	// Token: 0x040020AE RID: 8366
	private static readonly IntPtr NativeFieldInfoPtr_AnimationDirection;

	// Token: 0x040020AF RID: 8367
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundOn;

	// Token: 0x040020B0 RID: 8368
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundType;

	// Token: 0x040020B1 RID: 8369
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundColorOn;

	// Token: 0x040020B2 RID: 8370
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundChangesColor;

	// Token: 0x040020B3 RID: 8371
	private static readonly IntPtr NativeFieldInfoPtr_ClickCreatesNote;

	// Token: 0x040020B4 RID: 8372
	private static readonly IntPtr NativeFieldInfoPtr_MIDIEditingOn;

	// Token: 0x040020B5 RID: 8373
	private static readonly IntPtr NativeFieldInfoPtr_AddNotesOn;

	// Token: 0x040020B6 RID: 8374
	private static readonly IntPtr NativeFieldInfoPtr_ColorMode;

	// Token: 0x040020B7 RID: 8375
	private static readonly IntPtr NativeFieldInfoPtr_NoteStyle;

	// Token: 0x040020B8 RID: 8376
	private static readonly IntPtr NativeFieldInfoPtr_NoteDimensions;

	// Token: 0x040020B9 RID: 8377
	private static readonly IntPtr NativeFieldInfoPtr_NoteShape3D;

	// Token: 0x040020BA RID: 8378
	private static readonly IntPtr NativeFieldInfoPtr_NoteSize;

	// Token: 0x040020BB RID: 8379
	private static readonly IntPtr NativeFieldInfoPtr_NoteMinimumLength;

	// Token: 0x040020BC RID: 8380
	private static readonly IntPtr NativeFieldInfoPtr_WhiteBlackWidthRatio;

	// Token: 0x040020BD RID: 8381
	private static readonly IntPtr NativeFieldInfoPtr_NoteCornerRoundness;

	// Token: 0x040020BE RID: 8382
	private static readonly IntPtr NativeFieldInfoPtr_NoteEdgeWidth;

	// Token: 0x040020BF RID: 8383
	private static readonly IntPtr NativeFieldInfoPtr_NoteOpacity;

	// Token: 0x040020C0 RID: 8384
	private static readonly IntPtr NativeFieldInfoPtr_NotePositionDistortion;

	// Token: 0x040020C1 RID: 8385
	private static readonly IntPtr NativeFieldInfoPtr_NoteDepth;

	// Token: 0x040020C2 RID: 8386
	private static readonly IntPtr NativeFieldInfoPtr_BumpTextureScale;

	// Token: 0x040020C3 RID: 8387
	private static readonly IntPtr NativeFieldInfoPtr_BlackKeyDarkness;

	// Token: 0x040020C4 RID: 8388
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureReflectionOn;

	// Token: 0x040020C5 RID: 8389
	private static readonly IntPtr NativeFieldInfoPtr_NoteColorReflectionsOn;

	// Token: 0x040020C6 RID: 8390
	private static readonly IntPtr NativeFieldInfoPtr_NoteReflectivity;

	// Token: 0x040020C7 RID: 8391
	private static readonly IntPtr NativeFieldInfoPtr_ReflectionProbe;

	// Token: 0x040020C8 RID: 8392
	private static readonly IntPtr NativeFieldInfoPtr_SelectedNoteColor;

	// Token: 0x040020C9 RID: 8393
	private static readonly IntPtr NativeFieldInfoPtr_BarLinesOn;

	// Token: 0x040020CA RID: 8394
	private static readonly IntPtr NativeFieldInfoPtr_BarLinesOpacity;

	// Token: 0x040020CB RID: 8395
	private static readonly IntPtr NativeFieldInfoPtr_BarLineWidthConstant;

	// Token: 0x040020CC RID: 8396
	private static readonly IntPtr NativeFieldInfoPtr_KeyGuidesOn;

	// Token: 0x040020CD RID: 8397
	private static readonly IntPtr NativeFieldInfoPtr_KeyGuidesOpacity;

	// Token: 0x040020CE RID: 8398
	private static readonly IntPtr NativeFieldInfoPtr_KeyLabelsMode;

	// Token: 0x040020CF RID: 8399
	private static readonly IntPtr NativeFieldInfoPtr_KeyLabelsOpacity;

	// Token: 0x040020D0 RID: 8400
	private static readonly IntPtr NativeFieldInfoPtr_KeySignatureOverride;

	// Token: 0x040020D1 RID: 8401
	private static readonly IntPtr NativeFieldInfoPtr_KeySignatureOn;

	// Token: 0x040020D2 RID: 8402
	private static readonly IntPtr NativeFieldInfoPtr_TimeSignatureOn;

	// Token: 0x040020D3 RID: 8403
	private static readonly IntPtr NativeFieldInfoPtr_AspectGuideOn;

	// Token: 0x040020D4 RID: 8404
	private static readonly IntPtr NativeFieldInfoPtr_GradientDirection;

	// Token: 0x040020D5 RID: 8405
	private static readonly IntPtr NativeFieldInfoPtr_GradientAngle;

	// Token: 0x040020D6 RID: 8406
	private static readonly IntPtr NativeFieldInfoPtr_pianoRollMode;

	// Token: 0x040020D7 RID: 8407
	private static readonly IntPtr NativeFieldInfoPtr_SustainHoldOn;

	// Token: 0x040020D8 RID: 8408
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardSustainHoldOn;

	// Token: 0x040020D9 RID: 8409
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardOn;

	// Token: 0x040020DA RID: 8410
	private static readonly IntPtr NativeFieldInfoPtr_KeyTextureOn;

	// Token: 0x040020DB RID: 8411
	private static readonly IntPtr NativeFieldInfoPtr_NoteLabelsOn;

	// Token: 0x040020DC RID: 8412
	private static readonly IntPtr NativeFieldInfoPtr_NoteLabelType;

	// Token: 0x040020DD RID: 8413
	private static readonly IntPtr NativeFieldInfoPtr_NoteLabelSize;

	// Token: 0x040020DE RID: 8414
	private static readonly IntPtr NativeFieldInfoPtr_NoteLabelOpacity;

	// Token: 0x040020DF RID: 8415
	private static readonly IntPtr NativeFieldInfoPtr_NoteLabelSizeRatio;

	// Token: 0x040020E0 RID: 8416
	private static readonly IntPtr NativeFieldInfoPtr_ParticlesOn;

	// Token: 0x040020E1 RID: 8417
	private static readonly IntPtr NativeFieldInfoPtr_MainParticlesOn;

	// Token: 0x040020E2 RID: 8418
	private static readonly IntPtr NativeFieldInfoPtr_ParticleStreakletsOn;

	// Token: 0x040020E3 RID: 8419
	private static readonly IntPtr NativeFieldInfoPtr_ParticleSmokeOn;

	// Token: 0x040020E4 RID: 8420
	private static readonly IntPtr NativeFieldInfoPtr_LightsOn;

	// Token: 0x040020E5 RID: 8421
	private static readonly IntPtr NativeFieldInfoPtr_LightGlowOn;

	// Token: 0x040020E6 RID: 8422
	private static readonly IntPtr NativeFieldInfoPtr_LightRaysOn;

	// Token: 0x040020E7 RID: 8423
	private static readonly IntPtr NativeFieldInfoPtr_BrightCenterLightsOn;

	// Token: 0x040020E8 RID: 8424
	private static readonly IntPtr NativeFieldInfoPtr_LightGlowScale;

	// Token: 0x040020E9 RID: 8425
	private static readonly IntPtr NativeFieldInfoPtr_LightGlowStrength;

	// Token: 0x040020EA RID: 8426
	private static readonly IntPtr NativeFieldInfoPtr_LightRayOpacity;

	// Token: 0x040020EB RID: 8427
	private static readonly IntPtr NativeFieldInfoPtr_BrightCenterScale;

	// Token: 0x040020EC RID: 8428
	private static readonly IntPtr NativeFieldInfoPtr_BrightCenterOpacity;

	// Token: 0x040020ED RID: 8429
	private static readonly IntPtr NativeFieldInfoPtr_LightsAboveVideo;

	// Token: 0x040020EE RID: 8430
	private static readonly IntPtr NativeFieldInfoPtr_ArtificialShadowsOn;

	// Token: 0x040020EF RID: 8431
	private static readonly IntPtr NativeFieldInfoPtr_KeyLabelsOn;

	// Token: 0x040020F0 RID: 8432
	private static readonly IntPtr NativeFieldInfoPtr_GlowMasterOn;

	// Token: 0x040020F1 RID: 8433
	private static readonly IntPtr NativeFieldInfoPtr_NoteGlowOn;

	// Token: 0x040020F2 RID: 8434
	private static readonly IntPtr NativeFieldInfoPtr_GlowBrightness;

	// Token: 0x040020F3 RID: 8435
	private static readonly IntPtr NativeFieldInfoPtr_GlowIntensity;

	// Token: 0x040020F4 RID: 8436
	private static readonly IntPtr NativeFieldInfoPtr_GlowScatter;

	// Token: 0x040020F5 RID: 8437
	private static readonly IntPtr NativeFieldInfoPtr_GlowOpacity;

	// Token: 0x040020F6 RID: 8438
	private static readonly IntPtr NativeFieldInfoPtr_GlowSize;

	// Token: 0x040020F7 RID: 8439
	private static readonly IntPtr NativeFieldInfoPtr_BloomOn;

	// Token: 0x040020F8 RID: 8440
	private static readonly IntPtr NativeFieldInfoPtr_BloomIntensity;

	// Token: 0x040020F9 RID: 8441
	private static readonly IntPtr NativeFieldInfoPtr_BloomScatter;

	// Token: 0x040020FA RID: 8442
	private static readonly IntPtr NativeFieldInfoPtr_BloomThreshold;

	// Token: 0x040020FB RID: 8443
	private static readonly IntPtr NativeFieldInfoPtr_BloomAffectsParticles;

	// Token: 0x040020FC RID: 8444
	private static readonly IntPtr NativeFieldInfoPtr_NoteOutlineOn;

	// Token: 0x040020FD RID: 8445
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardSaberOn;

	// Token: 0x040020FE RID: 8446
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardSaberTurningOn;

	// Token: 0x040020FF RID: 8447
	private static readonly IntPtr NativeFieldInfoPtr_OutlineWidth;

	// Token: 0x04002100 RID: 8448
	private static readonly IntPtr NativeFieldInfoPtr_OutlineColor;

	// Token: 0x04002101 RID: 8449
	private static readonly IntPtr NativeFieldInfoPtr_OutlineDepth;

	// Token: 0x04002102 RID: 8450
	private static readonly IntPtr NativeFieldInfoPtr_OutlineBlend;

	// Token: 0x04002103 RID: 8451
	private static readonly IntPtr NativeFieldInfoPtr_OutlineBrightness;

	// Token: 0x04002104 RID: 8452
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight1On;

	// Token: 0x04002105 RID: 8453
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight1Intensity;

	// Token: 0x04002106 RID: 8454
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight1AngleX;

	// Token: 0x04002107 RID: 8455
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight1AngleY;

	// Token: 0x04002108 RID: 8456
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight2On;

	// Token: 0x04002109 RID: 8457
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight2Intensity;

	// Token: 0x0400210A RID: 8458
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight2AngleX;

	// Token: 0x0400210B RID: 8459
	private static readonly IntPtr NativeFieldInfoPtr_NoteLight2AngleY;

	// Token: 0x0400210C RID: 8460
	private static readonly IntPtr NativeFieldInfoPtr_NoteLightAmbient;

	// Token: 0x0400210D RID: 8461
	private static readonly IntPtr NativeFieldInfoPtr_SaberVideoFile;

	// Token: 0x0400210E RID: 8462
	private static readonly IntPtr NativeFieldInfoPtr_keyHue;

	// Token: 0x0400210F RID: 8463
	private static readonly IntPtr NativeFieldInfoPtr_undoHistory;

	// Token: 0x04002110 RID: 8464
	private static readonly IntPtr NativeFieldInfoPtr_PitchColors;

	// Token: 0x04002111 RID: 8465
	private static readonly IntPtr NativeFieldInfoPtr_TrackColors;

	// Token: 0x04002112 RID: 8466
	private static readonly IntPtr NativeFieldInfoPtr_UseChannelForTrackColor;

	// Token: 0x04002113 RID: 8467
	private static readonly IntPtr NativeFieldInfoPtr_NumberOfTracks;

	// Token: 0x04002114 RID: 8468
	private static readonly IntPtr NativeFieldInfoPtr_NumberOfGradientColors;

	// Token: 0x04002115 RID: 8469
	private static readonly IntPtr NativeFieldInfoPtr_TrackColorMode;

	// Token: 0x04002116 RID: 8470
	private static readonly IntPtr NativeFieldInfoPtr_RandomTrackColorOn;

	// Token: 0x04002117 RID: 8471
	private static readonly IntPtr NativeFieldInfoPtr_TrackDividePoints;

	// Token: 0x04002118 RID: 8472
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundColor;

	// Token: 0x04002119 RID: 8473
	private static readonly IntPtr NativeFieldInfoPtr_KeyColor;

	// Token: 0x0400211A RID: 8474
	private static readonly IntPtr NativeFieldInfoPtr_SaberColor;

	// Token: 0x0400211B RID: 8475
	private static readonly IntPtr NativeFieldInfoPtr_dynamicColor;

	// Token: 0x0400211C RID: 8476
	private static readonly IntPtr NativeFieldInfoPtr_CustomSaberColorOn;

	// Token: 0x0400211D RID: 8477
	private static readonly IntPtr NativeFieldInfoPtr_SaberPositionX;

	// Token: 0x0400211E RID: 8478
	private static readonly IntPtr NativeFieldInfoPtr_SaberScale;

	// Token: 0x0400211F RID: 8479
	private static readonly IntPtr NativeFieldInfoPtr_ColorSaveActiveIndex;

	// Token: 0x04002120 RID: 8480
	private static readonly IntPtr NativeFieldInfoPtr_ColorSaves;

	// Token: 0x04002121 RID: 8481
	private static readonly IntPtr NativeFieldInfoPtr_colorBrightnessFactor;

	// Token: 0x04002122 RID: 8482
	private static readonly IntPtr NativeFieldInfoPtr_colorDarknessFactor;

	// Token: 0x04002123 RID: 8483
	private static readonly IntPtr NativeFieldInfoPtr_GradientColors;

	// Token: 0x04002124 RID: 8484
	private static readonly IntPtr NativeFieldInfoPtr_GradientPoints;

	// Token: 0x04002125 RID: 8485
	private static readonly IntPtr NativeFieldInfoPtr_gradient;

	// Token: 0x04002126 RID: 8486
	private static readonly IntPtr NativeFieldInfoPtr_PaletteGradient;

	// Token: 0x04002127 RID: 8487
	private static readonly IntPtr NativeFieldInfoPtr_SaberGradient;

	// Token: 0x04002128 RID: 8488
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardGradient;

	// Token: 0x04002129 RID: 8489
	private static readonly IntPtr NativeFieldInfoPtr_channelColors;

	// Token: 0x0400212A RID: 8490
	private static readonly IntPtr NativeFieldInfoPtr_colorByChannelMode;

	// Token: 0x0400212B RID: 8491
	private static readonly IntPtr NativeFieldInfoPtr_Key;

	// Token: 0x0400212C RID: 8492
	private static readonly IntPtr NativeFieldInfoPtr_KeyQuality;

	// Token: 0x0400212D RID: 8493
	private static readonly IntPtr NativeFieldInfoPtr_AtonalAccidentals;

	// Token: 0x0400212E RID: 8494
	private static readonly IntPtr NativeFieldInfoPtr_undoHistoryIndex;

	// Token: 0x0400212F RID: 8495
	private static readonly IntPtr NativeFieldInfoPtr_keyboardReady;

	// Token: 0x04002130 RID: 8496
	private static readonly IntPtr NativeFieldInfoPtr_PitchDetectionOn;

	// Token: 0x04002131 RID: 8497
	private static readonly IntPtr NativeFieldInfoPtr_videoCaptureCam;

	// Token: 0x04002132 RID: 8498
	private static readonly IntPtr NativeFieldInfoPtr_UseMovieCapture;

	// Token: 0x04002133 RID: 8499
	private static readonly IntPtr NativeFieldInfoPtr_UseAVProVideo;

	// Token: 0x04002134 RID: 8500
	private static readonly IntPtr NativeFieldInfoPtr_UseTextureFrameCount;

	// Token: 0x04002135 RID: 8501
	private static readonly IntPtr NativeFieldInfoPtr_UseAVProSeekCompleted;

	// Token: 0x04002136 RID: 8502
	private static readonly IntPtr NativeFieldInfoPtr_UseAVProCamera;

	// Token: 0x04002137 RID: 8503
	private static readonly IntPtr NativeFieldInfoPtr_AVProVideoAllowed;

	// Token: 0x04002138 RID: 8504
	private static readonly IntPtr NativeFieldInfoPtr_UseMIDIJack;

	// Token: 0x04002139 RID: 8505
	private static readonly IntPtr NativeFieldInfoPtr_LiveMIDIDelayOn;

	// Token: 0x0400213A RID: 8506
	private static readonly IntPtr NativeFieldInfoPtr_LiveMIDIDelay;

	// Token: 0x0400213B RID: 8507
	private static readonly IntPtr NativeFieldInfoPtr_MIDIVelocityBoostOn;

	// Token: 0x0400213C RID: 8508
	private static readonly IntPtr NativeFieldInfoPtr_MIDIVelocityBoost;

	// Token: 0x0400213D RID: 8509
	private static readonly IntPtr NativeFieldInfoPtr_RenderVolumeBoost;

	// Token: 0x0400213E RID: 8510
	private static readonly IntPtr NativeFieldInfoPtr_RecordMIDI;

	// Token: 0x0400213F RID: 8511
	private static readonly IntPtr NativeFieldInfoPtr_RecordAudio;

	// Token: 0x04002140 RID: 8512
	private static readonly IntPtr NativeFieldInfoPtr_RecordVideo;

	// Token: 0x04002141 RID: 8513
	private static readonly IntPtr NativeFieldInfoPtr_captureVideoByTrack;

	// Token: 0x04002142 RID: 8514
	private static readonly IntPtr NativeFieldInfoPtr_videoMicEnabled;

	// Token: 0x04002143 RID: 8515
	private static readonly IntPtr NativeFieldInfoPtr_isRecording;

	// Token: 0x04002144 RID: 8516
	private static readonly IntPtr NativeFieldInfoPtr_isRecordingVideo;

	// Token: 0x04002145 RID: 8517
	private static readonly IntPtr NativeFieldInfoPtr_isCreatingVideo;

	// Token: 0x04002146 RID: 8518
	private static readonly IntPtr NativeFieldInfoPtr_recordCanceled;

	// Token: 0x04002147 RID: 8519
	private static readonly IntPtr NativeFieldInfoPtr_RenderAudio;

	// Token: 0x04002148 RID: 8520
	private static readonly IntPtr NativeFieldInfoPtr_renderAudioFirst;

	// Token: 0x04002149 RID: 8521
	private static readonly IntPtr NativeFieldInfoPtr_exportAudioWav;

	// Token: 0x0400214A RID: 8522
	private static readonly IntPtr NativeFieldInfoPtr_isRenderingVideo;

	// Token: 0x0400214B RID: 8523
	private static readonly IntPtr NativeFieldInfoPtr_isRenderingAudio;

	// Token: 0x0400214C RID: 8524
	private static readonly IntPtr NativeFieldInfoPtr_ShowRenderPreview;

	// Token: 0x0400214D RID: 8525
	private static readonly IntPtr NativeFieldInfoPtr_MIDIEditorVideoOn;

	// Token: 0x0400214E RID: 8526
	private static readonly IntPtr NativeFieldInfoPtr_VideoRendererEnabled;

	// Token: 0x0400214F RID: 8527
	private static readonly IntPtr NativeFieldInfoPtr_CameraViewOn;

	// Token: 0x04002150 RID: 8528
	private static readonly IntPtr NativeFieldInfoPtr_AspectRatio;

	// Token: 0x04002151 RID: 8529
	private static readonly IntPtr NativeFieldInfoPtr_RenderAspectRatio;

	// Token: 0x04002152 RID: 8530
	private static readonly IntPtr NativeFieldInfoPtr_Resolution;

	// Token: 0x04002153 RID: 8531
	private static readonly IntPtr NativeFieldInfoPtr_useBackingScaleFactor;

	// Token: 0x04002154 RID: 8532
	private static readonly IntPtr NativeFieldInfoPtr_Framerate;

	// Token: 0x04002155 RID: 8533
	private static readonly IntPtr NativeFieldInfoPtr_perfectCaptureOn;

	// Token: 0x04002156 RID: 8534
	private static readonly IntPtr NativeFieldInfoPtr_RenderFramerate;

	// Token: 0x04002157 RID: 8535
	private static readonly IntPtr NativeFieldInfoPtr_currentFramerate;

	// Token: 0x04002158 RID: 8536
	private static readonly IntPtr NativeFieldInfoPtr_VideoResolution;

	// Token: 0x04002159 RID: 8537
	private static readonly IntPtr NativeFieldInfoPtr_videoWidth;

	// Token: 0x0400215A RID: 8538
	private static readonly IntPtr NativeFieldInfoPtr_videoHeight;

	// Token: 0x0400215B RID: 8539
	private static readonly IntPtr NativeFieldInfoPtr_VideoQuality;

	// Token: 0x0400215C RID: 8540
	private static readonly IntPtr NativeFieldInfoPtr_VideoBitrate;

	// Token: 0x0400215D RID: 8541
	private static readonly IntPtr NativeFieldInfoPtr_RenderVideoCodec;

	// Token: 0x0400215E RID: 8542
	private static readonly IntPtr NativeFieldInfoPtr_RenderTransparent;

	// Token: 0x0400215F RID: 8543
	private static readonly IntPtr NativeFieldInfoPtr_RenderAudioCodec;

	// Token: 0x04002160 RID: 8544
	private static readonly IntPtr NativeFieldInfoPtr_RenderExtension;

	// Token: 0x04002161 RID: 8545
	private static readonly IntPtr NativeFieldInfoPtr_VideoCodecsMac;

	// Token: 0x04002162 RID: 8546
	private static readonly IntPtr NativeFieldInfoPtr_VideoCodecsWindows;

	// Token: 0x04002163 RID: 8547
	private static readonly IntPtr NativeFieldInfoPtr_AudioCodecsMac;

	// Token: 0x04002164 RID: 8548
	private static readonly IntPtr NativeFieldInfoPtr_AudioCodecsWindows;

	// Token: 0x04002165 RID: 8549
	private static readonly IntPtr NativeFieldInfoPtr_RenderExtensionsMac;

	// Token: 0x04002166 RID: 8550
	private static readonly IntPtr NativeFieldInfoPtr_RenderExtensionsWindows;

	// Token: 0x04002167 RID: 8551
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureOn;

	// Token: 0x04002168 RID: 8552
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureOpacity;

	// Token: 0x04002169 RID: 8553
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureBlendColor;

	// Token: 0x0400216A RID: 8554
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureScale;

	// Token: 0x0400216B RID: 8555
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureRotation;

	// Token: 0x0400216C RID: 8556
	private static readonly IntPtr NativeFieldInfoPtr_NoteTexturePositionTopBottom;

	// Token: 0x0400216D RID: 8557
	private static readonly IntPtr NativeFieldInfoPtr_NoteTexturePositionLeftRight;

	// Token: 0x0400216E RID: 8558
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureBrightness;

	// Token: 0x0400216F RID: 8559
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureContrast;

	// Token: 0x04002170 RID: 8560
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureHue;

	// Token: 0x04002171 RID: 8561
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureSaturation;

	// Token: 0x04002172 RID: 8562
	private static readonly IntPtr NativeFieldInfoPtr_NoteTextureMirroring;

	// Token: 0x04002173 RID: 8563
	private static readonly IntPtr NativeFieldInfoPtr_TextureMovesWithNotes;

	// Token: 0x04002174 RID: 8564
	private static readonly IntPtr NativeFieldInfoPtr_RandomizeTexture;

	// Token: 0x04002175 RID: 8565
	private static readonly IntPtr NativeFieldInfoPtr_TextureType;

	// Token: 0x04002176 RID: 8566
	private static readonly IntPtr NativeFieldInfoPtr_TextureDensity;

	// Token: 0x04002177 RID: 8567
	private static readonly IntPtr NativeFieldInfoPtr_TextureSpeed;

	// Token: 0x04002178 RID: 8568
	private static readonly IntPtr NativeFieldInfoPtr_TextureClarity;

	// Token: 0x04002179 RID: 8569
	private static readonly IntPtr NativeFieldInfoPtr_TextureTransparency;

	// Token: 0x0400217A RID: 8570
	private static readonly IntPtr NativeFieldInfoPtr_TextureQuality;

	// Token: 0x0400217B RID: 8571
	private static readonly IntPtr NativeFieldInfoPtr_TextureEmbossOn;

	// Token: 0x0400217C RID: 8572
	private static readonly IntPtr NativeFieldInfoPtr_TextureEmbossBlur;

	// Token: 0x0400217D RID: 8573
	private static readonly IntPtr NativeFieldInfoPtr_TextureEmbossDepth;

	// Token: 0x0400217E RID: 8574
	private static readonly IntPtr NativeFieldInfoPtr_TextureOriginalOpacity;

	// Token: 0x0400217F RID: 8575
	private static readonly IntPtr NativeFieldInfoPtr_TextureCutOutOn;

	// Token: 0x04002180 RID: 8576
	private static readonly IntPtr NativeFieldInfoPtr_TextureCutOutThreshold;

	// Token: 0x04002181 RID: 8577
	private static readonly IntPtr NativeFieldInfoPtr_TextureCutOutOpacity;

	// Token: 0x04002182 RID: 8578
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight1On;

	// Token: 0x04002183 RID: 8579
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight1Intensity;

	// Token: 0x04002184 RID: 8580
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight1AngleX;

	// Token: 0x04002185 RID: 8581
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight1AngleY;

	// Token: 0x04002186 RID: 8582
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight2On;

	// Token: 0x04002187 RID: 8583
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight2Intensity;

	// Token: 0x04002188 RID: 8584
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight2AngleX;

	// Token: 0x04002189 RID: 8585
	private static readonly IntPtr NativeFieldInfoPtr_TextureLight2AngleY;

	// Token: 0x0400218A RID: 8586
	private static readonly IntPtr NativeFieldInfoPtr_TextureLightAmbient;

	// Token: 0x0400218B RID: 8587
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageOn;

	// Token: 0x0400218C RID: 8588
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageOpacity;

	// Token: 0x0400218D RID: 8589
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageScale;

	// Token: 0x0400218E RID: 8590
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageRotation;

	// Token: 0x0400218F RID: 8591
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImagePositionTopBottom;

	// Token: 0x04002190 RID: 8592
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImagePositionLeftRight;

	// Token: 0x04002191 RID: 8593
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageBrightness;

	// Token: 0x04002192 RID: 8594
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageContrast;

	// Token: 0x04002193 RID: 8595
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageHue;

	// Token: 0x04002194 RID: 8596
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageSaturation;

	// Token: 0x04002195 RID: 8597
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageCropTop;

	// Token: 0x04002196 RID: 8598
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageCropBottom;

	// Token: 0x04002197 RID: 8599
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageCropLeft;

	// Token: 0x04002198 RID: 8600
	private static readonly IntPtr NativeFieldInfoPtr_BackgroundImageCropRight;

	// Token: 0x04002199 RID: 8601
	private static readonly IntPtr NativeFieldInfoPtr_PerformanceVideoOn;

	// Token: 0x0400219A RID: 8602
	private static readonly IntPtr NativeFieldInfoPtr_saberPlaybackSpeed;

	// Token: 0x0400219B RID: 8603
	private static readonly IntPtr NativeFieldInfoPtr_particleSimulationSpeed;

	// Token: 0x0400219C RID: 8604
	private static readonly IntPtr NativeFieldInfoPtr_MIDISound;

	// Token: 0x0400219D RID: 8605
	private static readonly IntPtr NativeFieldInfoPtr_NotesOn;

	// Token: 0x0400219E RID: 8606
	private static readonly IntPtr NativeFieldInfoPtr_NotesPosition;

	// Token: 0x0400219F RID: 8607
	private static readonly IntPtr NativeFieldInfoPtr_EditorColorMode;

	// Token: 0x040021A0 RID: 8608
	private static readonly IntPtr NativeFieldInfoPtr_EditorInterfacePosition;

	// Token: 0x040021A1 RID: 8609
	private static readonly IntPtr NativeFieldInfoPtr_visualizationPlaying;

	// Token: 0x040021A2 RID: 8610
	private static readonly IntPtr NativeFieldInfoPtr_VisualizationWasPlaying;

	// Token: 0x040021A3 RID: 8611
	private static readonly IntPtr NativeFieldInfoPtr_playing;

	// Token: 0x040021A4 RID: 8612
	private static readonly IntPtr NativeFieldInfoPtr_wasPlaying;

	// Token: 0x040021A5 RID: 8613
	private static readonly IntPtr NativeFieldInfoPtr_continuePlayingStored;

	// Token: 0x040021A6 RID: 8614
	private static readonly IntPtr NativeFieldInfoPtr_PlayExternalNotes;

	// Token: 0x040021A7 RID: 8615
	private static readonly IntPtr NativeFieldInfoPtr_LowAChangesPiece;

	// Token: 0x040021A8 RID: 8616
	private static readonly IntPtr NativeFieldInfoPtr_ClickChangesPiece;

	// Token: 0x040021A9 RID: 8617
	private static readonly IntPtr NativeFieldInfoPtr_mainCamera;

	// Token: 0x040021AA RID: 8618
	private static readonly IntPtr NativeFieldInfoPtr_overlayCamera;

	// Token: 0x040021AB RID: 8619
	private static readonly IntPtr NativeFieldInfoPtr_UniversalRenderDataMain;

	// Token: 0x040021AC RID: 8620
	private static readonly IntPtr NativeFieldInfoPtr_UniversalRenderDataBloom;

	// Token: 0x040021AD RID: 8621
	private static readonly IntPtr NativeFieldInfoPtr_ReflectorProbeObject;

	// Token: 0x040021AE RID: 8622
	private static readonly IntPtr NativeFieldInfoPtr_PostProcessingVolume;

	// Token: 0x040021AF RID: 8623
	private static readonly IntPtr NativeFieldInfoPtr_EditorCollider;

	// Token: 0x040021B0 RID: 8624
	private static readonly IntPtr NativeFieldInfoPtr_simpleIAPCanvas;

	// Token: 0x040021B1 RID: 8625
	private static readonly IntPtr NativeFieldInfoPtr_AppleEnvironment;

	// Token: 0x040021B2 RID: 8626
	private static readonly IntPtr NativeFieldInfoPtr_testWindowsPurchases;

	// Token: 0x040021B3 RID: 8627
	private static readonly IntPtr NativeFieldInfoPtr_testOneTimePurchases;

	// Token: 0x040021B4 RID: 8628
	private static readonly IntPtr NativeFieldInfoPtr_UsePabblyPurchases;

	// Token: 0x040021B5 RID: 8629
	private static readonly IntPtr NativeFieldInfoPtr_UsePaypalPurchases;

	// Token: 0x040021B6 RID: 8630
	private static readonly IntPtr NativeFieldInfoPtr_unlockedBuild;

	// Token: 0x040021B7 RID: 8631
	private static readonly IntPtr NativeFieldInfoPtr_screenshotBuild;

	// Token: 0x040021B8 RID: 8632
	private static readonly IntPtr NativeFieldInfoPtr_screenshotAspect;

	// Token: 0x040021B9 RID: 8633
	private static readonly IntPtr NativeFieldInfoPtr_TutorialVideoBuild;

	// Token: 0x040021BA RID: 8634
	private static readonly IntPtr NativeFieldInfoPtr_AppPreferences;

	// Token: 0x040021BB RID: 8635
	private static readonly IntPtr NativeFieldInfoPtr_internetReachabilityVerifier;

	// Token: 0x040021BC RID: 8636
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x040021BD RID: 8637
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x040021BE RID: 8638
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x040021BF RID: 8639
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_UnityWebRequest_0;

	// Token: 0x040021C0 RID: 8640
	private static readonly IntPtr NativeFieldInfoPtr_internetUnreachable;

	// Token: 0x040021C1 RID: 8641
	private static readonly IntPtr NativeFieldInfoPtr_unreachableTime;

	// Token: 0x040021C2 RID: 8642
	private static readonly IntPtr NativeFieldInfoPtr_maxUnreachableTime;

	// Token: 0x040021C3 RID: 8643
	private static readonly IntPtr NativeFieldInfoPtr_unreachableChecks;

	// Token: 0x040021C4 RID: 8644
	private static readonly IntPtr NativeFieldInfoPtr_firstRun;

	// Token: 0x040021C5 RID: 8645
	private static readonly IntPtr NativeFieldInfoPtr_parseInitialized;

	// Token: 0x040021C6 RID: 8646
	private static readonly IntPtr NativeFieldInfoPtr_sceneInitialized;

	// Token: 0x040021C7 RID: 8647
	private static readonly IntPtr NativeFieldInfoPtr_versionInformation;

	// Token: 0x040021C8 RID: 8648
	private static readonly IntPtr NativeFieldInfoPtr_IsArduinoBuild;

	// Token: 0x040021C9 RID: 8649
	private static readonly IntPtr NativeFieldInfoPtr_RecordDynamicColor;

	// Token: 0x040021CA RID: 8650
	private static readonly IntPtr NativeFieldInfoPtr_readDynamicColorFromPitchWheel;

	// Token: 0x040021CB RID: 8651
	private static readonly IntPtr NativeFieldInfoPtr_LightsAboveAndBelow;

	// Token: 0x040021CC RID: 8652
	private static readonly IntPtr NativeFieldInfoPtr_LimitDynamicSaturation;

	// Token: 0x040021CD RID: 8653
	private static readonly IntPtr NativeFieldInfoPtr_RandomChannelOut;

	// Token: 0x040021CE RID: 8654
	private static readonly IntPtr NativeFieldInfoPtr_RandomNumberOfChannels;

	// Token: 0x040021CF RID: 8655
	private static readonly IntPtr NativeFieldInfoPtr_InstallDate;

	// Token: 0x040021D0 RID: 8656
	private static readonly IntPtr NativeFieldInfoPtr_NavigationPanelHeightDesktop;

	// Token: 0x040021D1 RID: 8657
	private static readonly IntPtr NativeFieldInfoPtr_ButtonDesktopScale;

	// Token: 0x040021D2 RID: 8658
	private static readonly IntPtr NativeFieldInfoPtr_BackButtonDesktopScale;

	// Token: 0x040021D3 RID: 8659
	private static readonly IntPtr NativeFieldInfoPtr_TestMobileUI;

	// Token: 0x040021D4 RID: 8660
	private static readonly IntPtr NativeFieldInfoPtr_UseDesktopUI;

	// Token: 0x040021D5 RID: 8661
	private static readonly IntPtr NativeFieldInfoPtr_MinimizeVisualOn;

	// Token: 0x040021D6 RID: 8662
	private static readonly IntPtr NativeFieldInfoPtr_PresetCategory;

	// Token: 0x040021D7 RID: 8663
	private static readonly IntPtr NativeFieldInfoPtr_stop;

	// Token: 0x040021D8 RID: 8664
	private static readonly IntPtr NativeFieldInfoPtr_SettingsPanelWidth;

	// Token: 0x040021D9 RID: 8665
	private static readonly IntPtr NativeFieldInfoPtr_SettingsPanelRightWidth;

	// Token: 0x040021DA RID: 8666
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoInInUnique_0;

	// Token: 0x040021DB RID: 8667
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

	// Token: 0x040021DC RID: 8668
	private static readonly IntPtr NativeFieldInfoPtr_cameraSizeScaler;

	// Token: 0x040021DD RID: 8669
	private static readonly IntPtr NativeFieldInfoPtr_MaxEditorSpeed;

	// Token: 0x040021DE RID: 8670
	private static readonly IntPtr NativeFieldInfoPtr_Scheme;

	// Token: 0x040021DF RID: 8671
	private static readonly IntPtr NativeFieldInfoPtr_UniquePath;

	// Token: 0x040021E0 RID: 8672
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_0;

	// Token: 0x040021E1 RID: 8673
	private static readonly IntPtr NativeMethodInfoPtr_UpdateWatermark_Public_Void_0;

	// Token: 0x040021E2 RID: 8674
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_ObjectPublicSiGLStFGICStPISiCoENUnique_PDM_0;

	// Token: 0x040021E3 RID: 8675
	private static readonly IntPtr NativeMethodInfoPtr_ParseCurrentPiece_Public_Void_0;

	// Token: 0x040021E4 RID: 8676
	private static readonly IntPtr NativeMethodInfoPtr_AddUndoState_Public_Void_0;

	// Token: 0x040021E5 RID: 8677
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x040021E6 RID: 8678
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_EnumNPublicSealedvaOfPeErMiNe6vUnique_PDM_0;

	// Token: 0x040021E7 RID: 8679
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0;

	// Token: 0x040021E8 RID: 8680
	private static readonly IntPtr NativeMethodInfoPtr_remove_ScreenSizeChangeEvent_Public_rem_Void_MulticastDelegateNPublicSealedVoInInUnique_0;

	// Token: 0x040021E9 RID: 8681
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_0;

	// Token: 0x040021EA RID: 8682
	private static readonly IntPtr NativeMethodInfoPtr_UpdateUndoState_Public_Void_0;

	// Token: 0x040021EB RID: 8683
	private static readonly IntPtr NativeMethodInfoPtr_SetFramerate_Public_Void_0;

	// Token: 0x040021EC RID: 8684
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_set_Void_SceneSingleton_PDM_0;

	// Token: 0x040021ED RID: 8685
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x040021EE RID: 8686
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x040021EF RID: 8687
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x040021F0 RID: 8688
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_0;

	// Token: 0x040021F1 RID: 8689
	private static readonly IntPtr NativeMethodInfoPtr_FirstRunSetAVProVideo_Public_Void_0;

	// Token: 0x040021F2 RID: 8690
	private static readonly IntPtr NativeMethodInfoPtr_FloatStagToColorArray_Public_Il2CppReferenceArray_1_Il2CppStructArray_1_Color_Il2CppReferenceArray_1_Il2CppReferenceArray_1_Il2CppStructArray_1_Single_0;

	// Token: 0x040021F3 RID: 8691
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_1;

	// Token: 0x040021F4 RID: 8692
	private static readonly IntPtr NativeMethodInfoPtr_CreateColorSave_Public_ObjectPublicSiGLStFGICStPISiCoENUnique_0;

	// Token: 0x040021F5 RID: 8693
	private static readonly IntPtr NativeMethodInfoPtr_LoadPreferences_Public_Void_Boolean_Boolean_0;

	// Token: 0x040021F6 RID: 8694
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x040021F7 RID: 8695
	private static readonly IntPtr NativeMethodInfoPtr_InitializeInternetReachabilityVerifier_Public_Void_0;

	// Token: 0x040021F8 RID: 8696
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x040021F9 RID: 8697
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x040021FA RID: 8698
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x040021FB RID: 8699
	private static readonly IntPtr NativeMethodInfoPtr_ChangeSaveFileTo_Public_Void_Int32_Int32_0;

	// Token: 0x040021FC RID: 8700
	private static readonly IntPtr NativeMethodInfoPtr_RedoButtonAction_Public_Void_0;

	// Token: 0x040021FD RID: 8701
	private static readonly IntPtr NativeMethodInfoPtr_SetAspect_Public_Void_Boolean_Boolean_Boolean_0;

	// Token: 0x040021FE RID: 8702
	private static readonly IntPtr NativeMethodInfoPtr_SetPhysicalAnimationSpeed_Public_Void_0;

	// Token: 0x040021FF RID: 8703
	private static readonly IntPtr NativeMethodInfoPtr_CustomReachabilityDelegate_Public_Boolean_UnityWebRequest_String_0;

	// Token: 0x04002200 RID: 8704
	private static readonly IntPtr NativeMethodInfoPtr_SavePiecesXML_Public_Void_Boolean_Boolean_0;

	// Token: 0x04002201 RID: 8705
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04002202 RID: 8706
	private static readonly IntPtr NativeMethodInfoPtr_GetMinimized_Public_Boolean_0;

	// Token: 0x04002203 RID: 8707
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04002204 RID: 8708
	private static readonly IntPtr NativeMethodInfoPtr_CopySampleFiles_Public_Void_0;

	// Token: 0x04002205 RID: 8709
	private static readonly IntPtr NativeMethodInfoPtr_DeleteOldRenderFiles_Public_Void_0;

	// Token: 0x04002206 RID: 8710
	private static readonly IntPtr NativeMethodInfoPtr_SliderEndDragAction_Public_Void_0;

	// Token: 0x04002207 RID: 8711
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04002208 RID: 8712
	private static readonly IntPtr NativeMethodInfoPtr_FloatToColorArray_Public_Il2CppStructArray_1_Color_Il2CppReferenceArray_1_Il2CppStructArray_1_Single_0;

	// Token: 0x04002209 RID: 8713
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_Int32_PDM_0;

	// Token: 0x0400220A RID: 8714
	private static readonly IntPtr NativeMethodInfoPtr_CheckForReview_Public_Void_0;

	// Token: 0x0400220B RID: 8715
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x0400220C RID: 8716
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_1;

	// Token: 0x0400220D RID: 8717
	private static readonly IntPtr NativeMethodInfoPtr_GetUseAVProVideo_Public_Boolean_0;

	// Token: 0x0400220E RID: 8718
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_2;

	// Token: 0x0400220F RID: 8719
	private static readonly IntPtr NativeMethodInfoPtr_CopySampleSave_Public_Void_0;

	// Token: 0x04002210 RID: 8720
	private static readonly IntPtr NativeMethodInfoPtr_GetWK_Public_IEnumerator_0;

	// Token: 0x04002211 RID: 8721
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04002212 RID: 8722
	private static readonly IntPtr NativeMethodInfoPtr_LoadUndoState_Public_Void_0;

	// Token: 0x04002213 RID: 8723
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_IEnumerator_0;

	// Token: 0x04002214 RID: 8724
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Int32_Int32_2;

	// Token: 0x04002215 RID: 8725
	private static readonly IntPtr NativeMethodInfoPtr_LoadPiecesInSaveFile_Public_Void_Boolean_0;

	// Token: 0x04002216 RID: 8726
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04002217 RID: 8727
	private static readonly IntPtr NativeMethodInfoPtr_LoadSampleSaveFiles_Public_Void_0;

	// Token: 0x04002218 RID: 8728
	private static readonly IntPtr NativeMethodInfoPtr_SetBloom_Public_Void_Single_0;

	// Token: 0x04002219 RID: 8729
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_1;

	// Token: 0x0400221A RID: 8730
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x0400221B RID: 8731
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x0400221C RID: 8732
	private static readonly IntPtr NativeMethodInfoPtr_add_ScreenSizeChangeEvent_Public_add_Void_MulticastDelegateNPublicSealedVoInInUnique_0;

	// Token: 0x0400221D RID: 8733
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x0400221E RID: 8734
	private static readonly IntPtr NativeMethodInfoPtr_SetQualityLevel_Public_Void_0;

	// Token: 0x0400221F RID: 8735
	private static readonly IntPtr NativeMethodInfoPtr_GetNetTime_Public_Void_0;

	// Token: 0x04002220 RID: 8736
	private static readonly IntPtr NativeMethodInfoPtr_SwitchResolution_Public_Void_0;

	// Token: 0x04002221 RID: 8737
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_11;

	// Token: 0x04002222 RID: 8738
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_ParseObject_PDM_3;

	// Token: 0x04002223 RID: 8739
	private static readonly IntPtr NativeMethodInfoPtr_SetWatermarkPosition_Public_Void_0;

	// Token: 0x04002224 RID: 8740
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_SceneSingleton_0;

	// Token: 0x04002225 RID: 8741
	private static readonly IntPtr NativeMethodInfoPtr_GetK_Public_IEnumerator_0;

	// Token: 0x04002226 RID: 8742
	private static readonly IntPtr NativeMethodInfoPtr_ChangePieceTo_Public_IEnumerator_Int32_Boolean_Boolean_0;

	// Token: 0x04002227 RID: 8743
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04002228 RID: 8744
	private static readonly IntPtr NativeMethodInfoPtr_HandlePlatformSpecificPrefs_Public_Void_0;

	// Token: 0x04002229 RID: 8745
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_2;

	// Token: 0x0400222A RID: 8746
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_String_0;

	// Token: 0x0400222B RID: 8747
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_12;

	// Token: 0x0400222C RID: 8748
	private static readonly IntPtr NativeMethodInfoPtr_UpdateVersionList_Public_IEnumerator_0;

	// Token: 0x0400222D RID: 8749
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_FileInformation_PDM_0;

	// Token: 0x0400222E RID: 8750
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_13;

	// Token: 0x0400222F RID: 8751
	private static readonly IntPtr NativeMethodInfoPtr_ChangeColorSave_Public_Void_0;

	// Token: 0x04002230 RID: 8752
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_14;

	// Token: 0x04002231 RID: 8753
	private static readonly IntPtr NativeMethodInfoPtr_UndoButtonAction_Public_Void_0;

	// Token: 0x04002232 RID: 8754
	private static readonly IntPtr NativeMethodInfoPtr_LoadSaveFiles_Public_Void_0;

	// Token: 0x04002233 RID: 8755
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04002234 RID: 8756
	private static readonly IntPtr NativeMethodInfoPtr_SetVideoResolution_Public_Void_0;

	// Token: 0x020000E6 RID: 230
	[ObfuscatedName("SceneSingleton/AACHNBMPPDD")]
	public sealed class MulticastDelegateNPublicSealedVoInInUnique : MulticastDelegate
	{
		// Token: 0x06002AC3 RID: 10947 RVA: 0x000E5F10 File Offset: 0x000E4110
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 105488, RefRangeEnd = 105492, XrefRangeStart = 105482, XrefRangeEnd = 105488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MulticastDelegateNPublicSealedVoInInUnique(global::Il2CppSystem.Object param_1, IntPtr param_2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000E5F88 File Offset: 0x000E4188
		[CallerCount(0)]
		public unsafe void Invoke(int param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000E5FF0 File Offset: 0x000E41F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105492, XrefRangeEnd = 105498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(int param_1, int param_2, AsyncCallback param_3, global::Il2CppSystem.Object param_4)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000E609C File Offset: 0x000E429C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x000E60F8 File Offset: 0x000E42F8
		// Note: this type is marked as 'beforefieldinit'.
		static MulticastDelegateNPublicSealedVoInInUnique()
		{
			Il2CppClassPointerStore<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "AACHNBMPPDD");
			SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>.NativeClassPtr, 100669921);
			SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>.NativeClassPtr, 100669922);
			SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>.NativeClassPtr, 100669923);
			SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>.NativeClassPtr, 100669924);
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x000158D1 File Offset: 0x00013AD1
		public MulticastDelegateNPublicSealedVoInInUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000E6169 File Offset: 0x000E4369
		public static implicit operator SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique(Action<int, int> A_0)
		{
			return DelegateSupport.ConvertDelegate<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>(A_0);
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000E6171 File Offset: 0x000E4371
		public static SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique operator +(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique A_0, SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>();
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000E617F File Offset: 0x000E437F
		public static SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique operator -(SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique A_0, SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<SceneSingleton.MulticastDelegateNPublicSealedVoInInUnique>();
			}
			return delegate2;
		}

		// Token: 0x04002235 RID: 8757
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04002236 RID: 8758
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0;

		// Token: 0x04002237 RID: 8759
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0;

		// Token: 0x04002238 RID: 8760
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x020000E7 RID: 231
	[ObfuscatedName("SceneSingleton/HFPKCPKKPKE")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0 : global::Il2CppSystem.Object
	{
		// Token: 0x06002ACC RID: 10956 RVA: 0x000E6190 File Offset: 0x000E4390
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000E61F0 File Offset: 0x000E43F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000E6234 File Offset: 0x000E4434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105498, XrefRangeEnd = 105608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002ACF RID: 10959 RVA: 0x000E6284 File Offset: 0x000E4484
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000E62DC File Offset: 0x000E44DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105608, XrefRangeEnd = 105614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002AD1 RID: 10961 RVA: 0x000E6320 File Offset: 0x000E4520
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000E6378 File Offset: 0x000E4578
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0()
		{
			Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "HFPKCPKKPKE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, "<>1__state");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, "<>2__current");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_SceneSingleton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, "<>4__this");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, 100669925);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, 100669926);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, 100669927);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, 100669928);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, 100669929);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0>.NativeClassPtr, 100669930);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x000E6458 File Offset: 0x000E4658
		// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x000E6480 File Offset: 0x000E4680
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x000E64A4 File Offset: 0x000E46A4
		// (set) Token: 0x06002AD7 RID: 10967 RVA: 0x000E64D8 File Offset: 0x000E46D8
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x000E6500 File Offset: 0x000E4700
		// (set) Token: 0x06002AD9 RID: 10969 RVA: 0x000E6534 File Offset: 0x000E4734
		public unsafe SceneSingleton field_Public_SceneSingleton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_SceneSingleton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_SceneSingleton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002239 RID: 8761
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400223A RID: 8762
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400223B RID: 8763
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SceneSingleton_0;

		// Token: 0x0400223C RID: 8764
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400223D RID: 8765
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400223E RID: 8766
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400223F RID: 8767
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04002240 RID: 8768
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002241 RID: 8769
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020000E8 RID: 232
	[ObfuscatedName("SceneSingleton/BIOJDFPCNBC")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1 : global::Il2CppSystem.Object
	{
		// Token: 0x06002ADA RID: 10970 RVA: 0x000E655C File Offset: 0x000E475C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000E65BC File Offset: 0x000E47BC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000E6600 File Offset: 0x000E4800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105614, XrefRangeEnd = 105635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000E6650 File Offset: 0x000E4850
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000E66A8 File Offset: 0x000E48A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105635, XrefRangeEnd = 105641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000E66EC File Offset: 0x000E48EC
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000E6744 File Offset: 0x000E4944
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1()
		{
			Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "BIOJDFPCNBC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, "<>1__state");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, "<>2__current");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_SceneSingleton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, "<>4__this");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, 100669931);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, 100669932);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, 100669933);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, 100669934);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, 100669935);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1>.NativeClassPtr, 100669936);
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x000E6824 File Offset: 0x000E4A24
		// (set) Token: 0x06002AE3 RID: 10979 RVA: 0x000E684C File Offset: 0x000E4A4C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002AE4 RID: 10980 RVA: 0x000E6870 File Offset: 0x000E4A70
		// (set) Token: 0x06002AE5 RID: 10981 RVA: 0x000E68A4 File Offset: 0x000E4AA4
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002AE6 RID: 10982 RVA: 0x000E68CC File Offset: 0x000E4ACC
		// (set) Token: 0x06002AE7 RID: 10983 RVA: 0x000E6900 File Offset: 0x000E4B00
		public unsafe SceneSingleton field_Public_SceneSingleton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_SceneSingleton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_SceneSingleton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002242 RID: 8770
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04002243 RID: 8771
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04002244 RID: 8772
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SceneSingleton_0;

		// Token: 0x04002245 RID: 8773
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04002246 RID: 8774
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002247 RID: 8775
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04002248 RID: 8776
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04002249 RID: 8777
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400224A RID: 8778
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020000E9 RID: 233
	[ObfuscatedName("SceneSingleton/KNJBEKDIADJ")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2 : global::Il2CppSystem.Object
	{
		// Token: 0x06002AE8 RID: 10984 RVA: 0x000E6928 File Offset: 0x000E4B28
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x000E6988 File Offset: 0x000E4B88
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000E69CC File Offset: 0x000E4BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105641, XrefRangeEnd = 105662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x000E6A1C File Offset: 0x000E4C1C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000E6A74 File Offset: 0x000E4C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105662, XrefRangeEnd = 105668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06002AED RID: 10989 RVA: 0x000E6AB8 File Offset: 0x000E4CB8
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000E6B10 File Offset: 0x000E4D10
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2()
		{
			Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "KNJBEKDIADJ");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, "<>1__state");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, "<>2__current");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Public_SceneSingleton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, "<>4__this");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, 100669937);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, 100669938);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, 100669939);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, 100669940);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, 100669941);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2>.NativeClassPtr, 100669942);
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x000E6BF0 File Offset: 0x000E4DF0
		// (set) Token: 0x06002AF1 RID: 10993 RVA: 0x000E6C18 File Offset: 0x000E4E18
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002AF2 RID: 10994 RVA: 0x000E6C3C File Offset: 0x000E4E3C
		// (set) Token: 0x06002AF3 RID: 10995 RVA: 0x000E6C70 File Offset: 0x000E4E70
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06002AF4 RID: 10996 RVA: 0x000E6C98 File Offset: 0x000E4E98
		// (set) Token: 0x06002AF5 RID: 10997 RVA: 0x000E6CCC File Offset: 0x000E4ECC
		public unsafe SceneSingleton field_Public_SceneSingleton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Public_SceneSingleton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Public_SceneSingleton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400224B RID: 8779
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400224C RID: 8780
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400224D RID: 8781
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SceneSingleton_0;

		// Token: 0x0400224E RID: 8782
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400224F RID: 8783
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002250 RID: 8784
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04002251 RID: 8785
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04002252 RID: 8786
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002253 RID: 8787
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020000EA RID: 234
	[ObfuscatedName("SceneSingleton/GAHCKMDFDBL")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3 : global::Il2CppSystem.Object
	{
		// Token: 0x06002AF6 RID: 10998 RVA: 0x000E6CF4 File Offset: 0x000E4EF4
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000E6D54 File Offset: 0x000E4F54
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000E6D98 File Offset: 0x000E4F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105668, XrefRangeEnd = 105689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x000E6DE8 File Offset: 0x000E4FE8
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000E6E40 File Offset: 0x000E5040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105689, XrefRangeEnd = 105695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x000E6E84 File Offset: 0x000E5084
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000E6EDC File Offset: 0x000E50DC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3()
		{
			Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "GAHCKMDFDBL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, "<>1__state");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, "<>2__current");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Public_SceneSingleton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, "<>4__this");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, 100669943);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, 100669944);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, 100669945);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, 100669946);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, 100669947);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3>.NativeClassPtr, 100669948);
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x000E6FBC File Offset: 0x000E51BC
		// (set) Token: 0x06002AFF RID: 11007 RVA: 0x000E6FE4 File Offset: 0x000E51E4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002B00 RID: 11008 RVA: 0x000E7008 File Offset: 0x000E5208
		// (set) Token: 0x06002B01 RID: 11009 RVA: 0x000E703C File Offset: 0x000E523C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002B02 RID: 11010 RVA: 0x000E7064 File Offset: 0x000E5264
		// (set) Token: 0x06002B03 RID: 11011 RVA: 0x000E7098 File Offset: 0x000E5298
		public unsafe SceneSingleton field_Public_SceneSingleton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Public_SceneSingleton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScVoObMoInVoBoOb3.NativeFieldInfoPtr_field_Public_SceneSingleton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002254 RID: 8788
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04002255 RID: 8789
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04002256 RID: 8790
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SceneSingleton_0;

		// Token: 0x04002257 RID: 8791
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04002258 RID: 8792
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002259 RID: 8793
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400225A RID: 8794
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400225B RID: 8795
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400225C RID: 8796
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020000EB RID: 235
	[ObfuscatedName("SceneSingleton/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06002B04 RID: 11012 RVA: 0x000E70C0 File Offset: 0x000E52C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Internal_String_FileInfo_PDM_0(FileInfo f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x000E7124 File Offset: 0x000E5324
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000E7170 File Offset: 0x000E5370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Internal_String_FileInfo_PDM_1(FileInfo f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000E71D4 File Offset: 0x000E53D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Internal_String_FileInfo_PDM_2(FileInfo f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000E7238 File Offset: 0x000E5438
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique()
		{
			Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr);
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, "<>9");
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__532_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, "<>9__532_0");
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__533_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, "<>9__533_0");
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__534_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, "<>9__534_0");
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, 100669949);
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, 100669950);
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, 100669952);
			SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>.NativeClassPtr, 100669953);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x000E7304 File Offset: 0x000E5504
		// (set) Token: 0x06002B0B RID: 11019 RVA: 0x000E732F File Offset: 0x000E552F
		public unsafe static SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002B0C RID: 11020 RVA: 0x000E7344 File Offset: 0x000E5544
		// (set) Token: 0x06002B0D RID: 11021 RVA: 0x000E736F File Offset: 0x000E556F
		public unsafe static Func<FileInfo, string> __9__532_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__532_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FileInfo, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__532_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x000E7384 File Offset: 0x000E5584
		// (set) Token: 0x06002B0F RID: 11023 RVA: 0x000E73AF File Offset: 0x000E55AF
		public unsafe static Func<FileInfo, string> __9__533_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__533_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FileInfo, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__533_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x000E73C4 File Offset: 0x000E55C4
		// (set) Token: 0x06002B11 RID: 11025 RVA: 0x000E73EF File Offset: 0x000E55EF
		public unsafe static Func<FileInfo, string> __9__534_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__534_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FileInfo, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneSingleton.ObjectCompilerGeneratedNPrivateSealedObFu2FiStFu2FiStFuUnique.NativeFieldInfoPtr___9__534_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400225D RID: 8797
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x0400225E RID: 8798
		private static readonly IntPtr NativeFieldInfoPtr___9__532_0;

		// Token: 0x0400225F RID: 8799
		private static readonly IntPtr NativeFieldInfoPtr___9__533_0;

		// Token: 0x04002260 RID: 8800
		private static readonly IntPtr NativeFieldInfoPtr___9__534_0;

		// Token: 0x04002261 RID: 8801
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_0;

		// Token: 0x04002262 RID: 8802
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002263 RID: 8803
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_1;

		// Token: 0x04002264 RID: 8804
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_String_FileInfo_PDM_2;
	}

	// Token: 0x020000EC RID: 236
	[ObfuscatedName("SceneSingleton/EEBIHGGDOAL")]
	public sealed class ObjectNPrivateSealedScSitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06002B12 RID: 11026 RVA: 0x000E7404 File Offset: 0x000E5604
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedScSitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedScSitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000E7450 File Offset: 0x000E5650
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x000E74A0 File Offset: 0x000E56A0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedScSitiUnique()
		{
			Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedScSitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "EEBIHGGDOAL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedScSitiUnique>.NativeClassPtr);
			SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeFieldInfoPtr_field_Public_SceneSingleton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedScSitiUnique>.NativeClassPtr, "<>4__this");
			SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeFieldInfoPtr_timeStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedScSitiUnique>.NativeClassPtr, "timeStarted");
			SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedScSitiUnique>.NativeClassPtr, 100669954);
			SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedScSitiUnique>.NativeClassPtr, 100669955);
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedScSitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06002B16 RID: 11030 RVA: 0x000E751C File Offset: 0x000E571C
		// (set) Token: 0x06002B17 RID: 11031 RVA: 0x000E7550 File Offset: 0x000E5750
		public unsafe SceneSingleton field_Public_SceneSingleton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeFieldInfoPtr_field_Public_SceneSingleton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeFieldInfoPtr_field_Public_SceneSingleton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x000E7578 File Offset: 0x000E5778
		// (set) Token: 0x06002B19 RID: 11033 RVA: 0x000E75A0 File Offset: 0x000E57A0
		public unsafe float timeStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeFieldInfoPtr_timeStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedScSitiUnique.NativeFieldInfoPtr_timeStarted)) = value;
			}
		}

		// Token: 0x04002265 RID: 8805
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SceneSingleton_0;

		// Token: 0x04002266 RID: 8806
		private static readonly IntPtr NativeFieldInfoPtr_timeStarted;

		// Token: 0x04002267 RID: 8807
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002268 RID: 8808
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x020000ED RID: 237
	[ObfuscatedName("SceneSingleton/NOJDABDHHLO")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06002B1A RID: 11034 RVA: 0x000E75C4 File Offset: 0x000E57C4
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x000E7624 File Offset: 0x000E5824
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000E7668 File Offset: 0x000E5868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105695, XrefRangeEnd = 105803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002B1D RID: 11037 RVA: 0x000E76B8 File Offset: 0x000E58B8
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x000E7710 File Offset: 0x000E5910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105803, XrefRangeEnd = 105809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002B1F RID: 11039 RVA: 0x000E7754 File Offset: 0x000E5954
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x000E77AC File Offset: 0x000E59AC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique()
		{
			Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneSingleton>.NativeClassPtr, "NOJDABDHHLO");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, "<>1__state");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, "<>2__current");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Public_SceneSingleton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, "<>4__this");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_continuePlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, "continuePlaying");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_pieceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, "pieceIndex");
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, 100669956);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, 100669957);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, 100669958);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, 100669959);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, 100669960);
			SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique>.NativeClassPtr, 100669961);
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x000E78B4 File Offset: 0x000E5AB4
		// (set) Token: 0x06002B23 RID: 11043 RVA: 0x000E78DC File Offset: 0x000E5ADC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002B24 RID: 11044 RVA: 0x000E7900 File Offset: 0x000E5B00
		// (set) Token: 0x06002B25 RID: 11045 RVA: 0x000E7934 File Offset: 0x000E5B34
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x000E795C File Offset: 0x000E5B5C
		// (set) Token: 0x06002B27 RID: 11047 RVA: 0x000E7990 File Offset: 0x000E5B90
		public unsafe SceneSingleton field_Public_SceneSingleton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Public_SceneSingleton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_field_Public_SceneSingleton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x000E79B8 File Offset: 0x000E5BB8
		// (set) Token: 0x06002B29 RID: 11049 RVA: 0x000E79E0 File Offset: 0x000E5BE0
		public unsafe bool continuePlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_continuePlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_continuePlaying)) = value;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x000E7A04 File Offset: 0x000E5C04
		// (set) Token: 0x06002B2B RID: 11051 RVA: 0x000E7A2C File Offset: 0x000E5C2C
		public unsafe int pieceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_pieceIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneSingleton.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObScBocopiInObObUnique.NativeFieldInfoPtr_pieceIndex)) = value;
			}
		}

		// Token: 0x04002269 RID: 8809
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400226A RID: 8810
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400226B RID: 8811
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_SceneSingleton_0;

		// Token: 0x0400226C RID: 8812
		private static readonly IntPtr NativeFieldInfoPtr_continuePlaying;

		// Token: 0x0400226D RID: 8813
		private static readonly IntPtr NativeFieldInfoPtr_pieceIndex;

		// Token: 0x0400226E RID: 8814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400226F RID: 8815
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002270 RID: 8816
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04002271 RID: 8817
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04002272 RID: 8818
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002273 RID: 8819
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
