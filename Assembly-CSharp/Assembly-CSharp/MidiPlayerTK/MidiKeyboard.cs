using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000394 RID: 916
	public class MidiKeyboard : Object
	{
		// Token: 0x0600A21F RID: 41503 RVA: 0x0035A2FC File Offset: 0x003584FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 379618, RefRangeEnd = 379619, XrefRangeStart = 379605, XrefRangeEnd = 379618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnActionInputMidi(Action<MPTKEvent> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_add_OnActionInputMidi_Public_Static_add_Void_Action_1_MPTKEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A220 RID: 41504 RVA: 0x0035A348 File Offset: 0x00358548
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 379632, RefRangeEnd = 379633, XrefRangeStart = 379619, XrefRangeEnd = 379632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnActionInputMidi(Action<MPTKEvent> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_remove_OnActionInputMidi_Public_Static_rem_Void_Action_1_MPTKEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A221 RID: 41505 RVA: 0x0035A394 File Offset: 0x00358594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379633, XrefRangeEnd = 379635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_ClearReadQueue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_ClearReadQueue_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A222 RID: 41506 RVA: 0x0035A3D8 File Offset: 0x003585D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 379644, RefRangeEnd = 379645, XrefRangeStart = 379635, XrefRangeEnd = 379644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MPTKEvent MPTK_Read()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_Read_Public_Static_MPTKEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr3) : null;
		}

		// Token: 0x0600A223 RID: 41507 RVA: 0x0035A420 File Offset: 0x00358620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379645, XrefRangeEnd = 379647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong _mptkRead()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr__mptkRead_Private_Static_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A224 RID: 41508 RVA: 0x0035A464 File Offset: 0x00358664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379647, XrefRangeEnd = 379649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_SizeReadQueue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_SizeReadQueue_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A225 RID: 41509 RVA: 0x0035A4A8 File Offset: 0x003586A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 379651, RefRangeEnd = 379652, XrefRangeStart = 379649, XrefRangeEnd = 379651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_CountInp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_CountInp_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A226 RID: 41510 RVA: 0x0035A4EC File Offset: 0x003586EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379652, XrefRangeEnd = 379654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_CountOut()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_CountOut_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A227 RID: 41511 RVA: 0x0035A530 File Offset: 0x00358730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 379663, RefRangeEnd = 379664, XrefRangeStart = 379654, XrefRangeEnd = 379663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MPTK_GetInpName(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_GetInpName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600A228 RID: 41512 RVA: 0x0035A580 File Offset: 0x00358780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379664, XrefRangeEnd = 379666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr _mptkGetInpName(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr__mptkGetInpName_Private_Static_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600A229 RID: 41513 RVA: 0x0035A5D4 File Offset: 0x003587D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379666, XrefRangeEnd = 379675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MPTK_GetOutName(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_GetOutName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600A22A RID: 41514 RVA: 0x0035A624 File Offset: 0x00358824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379675, XrefRangeEnd = 379677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr _mptkGetOutName(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr__mptkGetOutName_Private_Static_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600A22B RID: 41515 RVA: 0x0035A678 File Offset: 0x00358878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379677, XrefRangeEnd = 379679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_OpenOut(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_OpenOut_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A22C RID: 41516 RVA: 0x0035A6C0 File Offset: 0x003588C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379679, XrefRangeEnd = 379681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_CloseOut(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_CloseOut_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A22D RID: 41517 RVA: 0x0035A708 File Offset: 0x00358908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379681, XrefRangeEnd = 379703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_PlayEvent(MPTKEvent evnt, int device)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evnt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref device;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_PlayEvent_Public_Static_Void_MPTKEvent_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A22E RID: 41518 RVA: 0x0035A768 File Offset: 0x00358968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379703, XrefRangeEnd = 379712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void delayedPlayThread(int device, ulong data, float delayMS)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMS;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_delayedPlayThread_Private_Static_Void_Int32_UInt64_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A22F RID: 41519 RVA: 0x0035A7D4 File Offset: 0x003589D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 379714, RefRangeEnd = 379717, XrefRangeStart = 379712, XrefRangeEnd = 379714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _mptkWrite(int index, ulong data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr__mptkWrite_Private_Static_Void_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A230 RID: 41520 RVA: 0x0035A82C File Offset: 0x00358A2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 379719, RefRangeEnd = 379720, XrefRangeStart = 379717, XrefRangeEnd = 379719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_OpenAllInp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_OpenAllInp_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A231 RID: 41521 RVA: 0x0035A860 File Offset: 0x00358A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379720, XrefRangeEnd = 379722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_CloseAllInp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_CloseAllInp_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A232 RID: 41522 RVA: 0x0035A894 File Offset: 0x00358A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379722, XrefRangeEnd = 379727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_ExcludeSystemMessage(bool exclude)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exclude;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_ExcludeSystemMessage_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A233 RID: 41523 RVA: 0x0035A8DC File Offset: 0x00358ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379727, XrefRangeEnd = 379729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mptkExcludeSystemMessage(bool exclude)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exclude;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_mptkExcludeSystemMessage_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A234 RID: 41524 RVA: 0x0035A924 File Offset: 0x00358B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379729, XrefRangeEnd = 379744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MPTK_Version()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_Version_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600A235 RID: 41525 RVA: 0x0035A960 File Offset: 0x00358B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379744, XrefRangeEnd = 379746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr _mptkVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr__mptkVersion_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A236 RID: 41526 RVA: 0x0035A9A4 File Offset: 0x00358BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379746, XrefRangeEnd = 379748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_iVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_iVersion_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A237 RID: 41527 RVA: 0x0035A9E8 File Offset: 0x00358BE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 379766, RefRangeEnd = 379768, XrefRangeStart = 379748, XrefRangeEnd = 379766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_SetRealTimeRead()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_SetRealTimeRead_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A238 RID: 41528 RVA: 0x0035AA1C File Offset: 0x00358C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379768, XrefRangeEnd = 379770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTKSetMidiMsgCB(MidiKeyboard.MidiMsgDelegate fp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTKSetMidiMsgCB_Private_Static_Void_MidiMsgDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A239 RID: 41529 RVA: 0x0035AA68 File Offset: 0x00358C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379770, XrefRangeEnd = 379793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MidiMsgCB(ulong data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MidiMsgCB_Private_Static_Void_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A23A RID: 41530 RVA: 0x0035AAB0 File Offset: 0x00358CB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 379799, RefRangeEnd = 379801, XrefRangeStart = 379793, XrefRangeEnd = 379799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTK_UnsetRealTimeRead()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_UnsetRealTimeRead_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A23B RID: 41531 RVA: 0x0035AAE4 File Offset: 0x00358CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379801, XrefRangeEnd = 379803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MPTKUnsetMidiMsgCB()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTKUnsetMidiMsgCB_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A23C RID: 41532 RVA: 0x0035AB18 File Offset: 0x00358D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379803, XrefRangeEnd = 379817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DebugCallBack(IntPtr n, int m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_DebugCallBack_Private_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A23D RID: 41533 RVA: 0x0035AB70 File Offset: 0x00358D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379817, XrefRangeEnd = 379819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDebugCB(MidiKeyboard.DebugDelegate fp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_SetDebugCB_Private_Static_Void_DebugDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A23E RID: 41534 RVA: 0x0035ABBC File Offset: 0x00358DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379819, XrefRangeEnd = 379821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnsetDebugCB()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_UnsetDebugCB_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A23F RID: 41535 RVA: 0x0035ABF0 File Offset: 0x00358DF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 379834, RefRangeEnd = 379835, XrefRangeStart = 379821, XrefRangeEnd = 379834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MPTK_Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_MPTK_Init_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A240 RID: 41536 RVA: 0x0035AC34 File Offset: 0x00358E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379835, XrefRangeEnd = 379837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _mptkInit(int sig)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sig;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr__mptkInit_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700200A RID: 8202
		// (get) Token: 0x0600A241 RID: 41537 RVA: 0x0035AC7C File Offset: 0x00358E7C
		public unsafe static MidiKeyboard.PluginError MPTK_LastStatus
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 379843, RefRangeEnd = 379844, XrefRangeStart = 379837, XrefRangeEnd = 379843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_get_MPTK_LastStatus_Public_Static_get_PluginError_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600A242 RID: 41538 RVA: 0x0035ACC0 File Offset: 0x00358EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379844, XrefRangeEnd = 379846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mptkLastStatus()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr_mptkLastStatus_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600A243 RID: 41539 RVA: 0x0035AD04 File Offset: 0x00358F04
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiKeyboard()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A244 RID: 41540 RVA: 0x0035AD50 File Offset: 0x00358F50
		// Note: this type is marked as 'beforefieldinit'.
		static MidiKeyboard()
		{
			Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiKeyboard");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr);
			MidiKeyboard.NativeFieldInfoPtr_OnActionInputMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, "OnActionInputMidi");
			MidiKeyboard.NativeFieldInfoPtr_msgPluginsNotFound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, "msgPluginsNotFound");
			MidiKeyboard.NativeMethodInfoPtr_add_OnActionInputMidi_Public_Static_add_Void_Action_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688620);
			MidiKeyboard.NativeMethodInfoPtr_remove_OnActionInputMidi_Public_Static_rem_Void_Action_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688621);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_ClearReadQueue_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688622);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_Read_Public_Static_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688623);
			MidiKeyboard.NativeMethodInfoPtr__mptkRead_Private_Static_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688624);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_SizeReadQueue_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688625);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_CountInp_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688626);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_CountOut_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688627);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_GetInpName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688628);
			MidiKeyboard.NativeMethodInfoPtr__mptkGetInpName_Private_Static_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688629);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_GetOutName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688630);
			MidiKeyboard.NativeMethodInfoPtr__mptkGetOutName_Private_Static_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688631);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_OpenOut_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688632);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_CloseOut_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688633);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_PlayEvent_Public_Static_Void_MPTKEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688634);
			MidiKeyboard.NativeMethodInfoPtr_delayedPlayThread_Private_Static_Void_Int32_UInt64_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688635);
			MidiKeyboard.NativeMethodInfoPtr__mptkWrite_Private_Static_Void_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688636);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_OpenAllInp_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688637);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_CloseAllInp_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688638);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_ExcludeSystemMessage_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688639);
			MidiKeyboard.NativeMethodInfoPtr_mptkExcludeSystemMessage_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688640);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_Version_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688641);
			MidiKeyboard.NativeMethodInfoPtr__mptkVersion_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688642);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_iVersion_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688643);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_SetRealTimeRead_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688644);
			MidiKeyboard.NativeMethodInfoPtr_MPTKSetMidiMsgCB_Private_Static_Void_MidiMsgDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688645);
			MidiKeyboard.NativeMethodInfoPtr_MidiMsgCB_Private_Static_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688646);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_UnsetRealTimeRead_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688647);
			MidiKeyboard.NativeMethodInfoPtr_MPTKUnsetMidiMsgCB_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688648);
			MidiKeyboard.NativeMethodInfoPtr_DebugCallBack_Private_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688649);
			MidiKeyboard.NativeMethodInfoPtr_SetDebugCB_Private_Static_Void_DebugDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688650);
			MidiKeyboard.NativeMethodInfoPtr_UnsetDebugCB_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688651);
			MidiKeyboard.NativeMethodInfoPtr_MPTK_Init_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688652);
			MidiKeyboard.NativeMethodInfoPtr__mptkInit_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688653);
			MidiKeyboard.NativeMethodInfoPtr_get_MPTK_LastStatus_Public_Static_get_PluginError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688654);
			MidiKeyboard.NativeMethodInfoPtr_mptkLastStatus_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688655);
			MidiKeyboard.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, 100688656);
		}

		// Token: 0x0600A245 RID: 41541 RVA: 0x00003C40 File Offset: 0x00001E40
		public MidiKeyboard(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002008 RID: 8200
		// (get) Token: 0x0600A246 RID: 41542 RVA: 0x0035B08C File Offset: 0x0035928C
		// (set) Token: 0x0600A247 RID: 41543 RVA: 0x0035B0B7 File Offset: 0x003592B7
		public unsafe static Action<MPTKEvent> OnActionInputMidi
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiKeyboard.NativeFieldInfoPtr_OnActionInputMidi, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MPTKEvent>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiKeyboard.NativeFieldInfoPtr_OnActionInputMidi, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002009 RID: 8201
		// (get) Token: 0x0600A248 RID: 41544 RVA: 0x0035B0CC File Offset: 0x003592CC
		// (set) Token: 0x0600A249 RID: 41545 RVA: 0x0035B0EC File Offset: 0x003592EC
		public unsafe static string msgPluginsNotFound
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiKeyboard.NativeFieldInfoPtr_msgPluginsNotFound, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiKeyboard.NativeFieldInfoPtr_msgPluginsNotFound, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040082C0 RID: 33472
		private static readonly IntPtr NativeFieldInfoPtr_OnActionInputMidi;

		// Token: 0x040082C1 RID: 33473
		private static readonly IntPtr NativeFieldInfoPtr_msgPluginsNotFound;

		// Token: 0x040082C2 RID: 33474
		private static readonly IntPtr NativeMethodInfoPtr_add_OnActionInputMidi_Public_Static_add_Void_Action_1_MPTKEvent_0;

		// Token: 0x040082C3 RID: 33475
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnActionInputMidi_Public_Static_rem_Void_Action_1_MPTKEvent_0;

		// Token: 0x040082C4 RID: 33476
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ClearReadQueue_Public_Static_Int32_0;

		// Token: 0x040082C5 RID: 33477
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Read_Public_Static_MPTKEvent_0;

		// Token: 0x040082C6 RID: 33478
		private static readonly IntPtr NativeMethodInfoPtr__mptkRead_Private_Static_UInt64_0;

		// Token: 0x040082C7 RID: 33479
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SizeReadQueue_Public_Static_Int32_0;

		// Token: 0x040082C8 RID: 33480
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_CountInp_Public_Static_Int32_0;

		// Token: 0x040082C9 RID: 33481
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_CountOut_Public_Static_Int32_0;

		// Token: 0x040082CA RID: 33482
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_GetInpName_Public_Static_String_Int32_0;

		// Token: 0x040082CB RID: 33483
		private static readonly IntPtr NativeMethodInfoPtr__mptkGetInpName_Private_Static_IntPtr_Int32_0;

		// Token: 0x040082CC RID: 33484
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_GetOutName_Public_Static_String_Int32_0;

		// Token: 0x040082CD RID: 33485
		private static readonly IntPtr NativeMethodInfoPtr__mptkGetOutName_Private_Static_IntPtr_Int32_0;

		// Token: 0x040082CE RID: 33486
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_OpenOut_Public_Static_Void_Int32_0;

		// Token: 0x040082CF RID: 33487
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_CloseOut_Public_Static_Void_Int32_0;

		// Token: 0x040082D0 RID: 33488
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayEvent_Public_Static_Void_MPTKEvent_Int32_0;

		// Token: 0x040082D1 RID: 33489
		private static readonly IntPtr NativeMethodInfoPtr_delayedPlayThread_Private_Static_Void_Int32_UInt64_Single_0;

		// Token: 0x040082D2 RID: 33490
		private static readonly IntPtr NativeMethodInfoPtr__mptkWrite_Private_Static_Void_Int32_UInt64_0;

		// Token: 0x040082D3 RID: 33491
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_OpenAllInp_Public_Static_Void_0;

		// Token: 0x040082D4 RID: 33492
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_CloseAllInp_Public_Static_Void_0;

		// Token: 0x040082D5 RID: 33493
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ExcludeSystemMessage_Public_Static_Void_Boolean_0;

		// Token: 0x040082D6 RID: 33494
		private static readonly IntPtr NativeMethodInfoPtr_mptkExcludeSystemMessage_Private_Static_Void_Boolean_0;

		// Token: 0x040082D7 RID: 33495
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Version_Public_Static_String_0;

		// Token: 0x040082D8 RID: 33496
		private static readonly IntPtr NativeMethodInfoPtr__mptkVersion_Private_Static_IntPtr_0;

		// Token: 0x040082D9 RID: 33497
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_iVersion_Private_Static_Int32_0;

		// Token: 0x040082DA RID: 33498
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SetRealTimeRead_Public_Static_Void_0;

		// Token: 0x040082DB RID: 33499
		private static readonly IntPtr NativeMethodInfoPtr_MPTKSetMidiMsgCB_Private_Static_Void_MidiMsgDelegate_0;

		// Token: 0x040082DC RID: 33500
		private static readonly IntPtr NativeMethodInfoPtr_MidiMsgCB_Private_Static_Void_UInt64_0;

		// Token: 0x040082DD RID: 33501
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_UnsetRealTimeRead_Public_Static_Void_0;

		// Token: 0x040082DE RID: 33502
		private static readonly IntPtr NativeMethodInfoPtr_MPTKUnsetMidiMsgCB_Private_Static_Void_0;

		// Token: 0x040082DF RID: 33503
		private static readonly IntPtr NativeMethodInfoPtr_DebugCallBack_Private_Static_Void_IntPtr_Int32_0;

		// Token: 0x040082E0 RID: 33504
		private static readonly IntPtr NativeMethodInfoPtr_SetDebugCB_Private_Static_Void_DebugDelegate_0;

		// Token: 0x040082E1 RID: 33505
		private static readonly IntPtr NativeMethodInfoPtr_UnsetDebugCB_Private_Static_Void_0;

		// Token: 0x040082E2 RID: 33506
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Init_Public_Static_Boolean_0;

		// Token: 0x040082E3 RID: 33507
		private static readonly IntPtr NativeMethodInfoPtr__mptkInit_Private_Static_Void_Int32_0;

		// Token: 0x040082E4 RID: 33508
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_LastStatus_Public_Static_get_PluginError_0;

		// Token: 0x040082E5 RID: 33509
		private static readonly IntPtr NativeMethodInfoPtr_mptkLastStatus_Private_Static_Int32_0;

		// Token: 0x040082E6 RID: 33510
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000395 RID: 917
		public enum PluginError
		{
			// Token: 0x040082E8 RID: 33512
			OK,
			// Token: 0x040082E9 RID: 33513
			EnumValue1,
			// Token: 0x040082EA RID: 33514
			EnumValue2,
			// Token: 0x040082EB RID: 33515
			DRIVERNOTENABLED,
			// Token: 0x040082EC RID: 33516
			EnumValue4,
			// Token: 0x040082ED RID: 33517
			EnumValue5,
			// Token: 0x040082EE RID: 33518
			EnumValue6,
			// Token: 0x040082EF RID: 33519
			EnumValue7,
			// Token: 0x040082F0 RID: 33520
			EnumValue8,
			// Token: 0x040082F1 RID: 33521
			EnumValue9,
			// Token: 0x040082F2 RID: 33522
			EnumValue10,
			// Token: 0x040082F3 RID: 33523
			EnumValue11,
			// Token: 0x040082F4 RID: 33524
			EnumValue12,
			// Token: 0x040082F5 RID: 33525
			EnumValue13,
			// Token: 0x040082F6 RID: 33526
			EnumValue14,
			// Token: 0x040082F7 RID: 33527
			EnumValue15,
			// Token: 0x040082F8 RID: 33528
			EnumValue16,
			// Token: 0x040082F9 RID: 33529
			EnumValue17,
			// Token: 0x040082FA RID: 33530
			EnumValue18,
			// Token: 0x040082FB RID: 33531
			EnumValue19,
			// Token: 0x040082FC RID: 33532
			EnumValue20,
			// Token: 0x040082FD RID: 33533
			EnumValue21,
			// Token: 0x040082FE RID: 33534
			EnumValue21 = 21
		}

		// Token: 0x02000396 RID: 918
		public sealed class MidiMsgDelegate : MulticastDelegate
		{
			// Token: 0x0600A24A RID: 41546 RVA: 0x0035B104 File Offset: 0x00359304
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 379571, RefRangeEnd = 379575, XrefRangeStart = 379565, XrefRangeEnd = 379571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MidiMsgDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboard.MidiMsgDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600A24B RID: 41547 RVA: 0x0035B17C File Offset: 0x0035937C
			[CallerCount(0)]
			public unsafe void Invoke(ulong data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref data;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600A24C RID: 41548 RVA: 0x0035B1D0 File Offset: 0x003593D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379575, XrefRangeEnd = 379579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(ulong data, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref data;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_UInt64_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600A24D RID: 41549 RVA: 0x0035B268 File Offset: 0x00359468
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600A24E RID: 41550 RVA: 0x0035B2C4 File Offset: 0x003594C4
			// Note: this type is marked as 'beforefieldinit'.
			static MidiMsgDelegate()
			{
				Il2CppClassPointerStore<MidiKeyboard.MidiMsgDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, "MidiMsgDelegate");
				MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.MidiMsgDelegate>.NativeClassPtr, 100688658);
				MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.MidiMsgDelegate>.NativeClassPtr, 100688659);
				MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_UInt64_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.MidiMsgDelegate>.NativeClassPtr, 100688660);
				MidiKeyboard.MidiMsgDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.MidiMsgDelegate>.NativeClassPtr, 100688661);
			}

			// Token: 0x0600A24F RID: 41551 RVA: 0x000158D1 File Offset: 0x00013AD1
			public MidiMsgDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600A250 RID: 41552 RVA: 0x0035B335 File Offset: 0x00359535
			public static implicit operator MidiKeyboard.MidiMsgDelegate(Action<ulong> A_0)
			{
				return DelegateSupport.ConvertDelegate<MidiKeyboard.MidiMsgDelegate>(A_0);
			}

			// Token: 0x0600A251 RID: 41553 RVA: 0x0035B33D File Offset: 0x0035953D
			public static MidiKeyboard.MidiMsgDelegate operator +(MidiKeyboard.MidiMsgDelegate A_0, MidiKeyboard.MidiMsgDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MidiKeyboard.MidiMsgDelegate>();
			}

			// Token: 0x0600A252 RID: 41554 RVA: 0x0035B34B File Offset: 0x0035954B
			public static MidiKeyboard.MidiMsgDelegate operator -(MidiKeyboard.MidiMsgDelegate A_0, MidiKeyboard.MidiMsgDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MidiKeyboard.MidiMsgDelegate>();
				}
				return delegate2;
			}

			// Token: 0x040082FF RID: 33535
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04008300 RID: 33536
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UInt64_0;

			// Token: 0x04008301 RID: 33537
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_UInt64_AsyncCallback_Object_0;

			// Token: 0x04008302 RID: 33538
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000397 RID: 919
		public sealed class DebugDelegate : MulticastDelegate
		{
			// Token: 0x0600A253 RID: 41555 RVA: 0x0035B35C File Offset: 0x0035955C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379579, XrefRangeEnd = 379585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DebugDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboard.DebugDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.DebugDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600A254 RID: 41556 RVA: 0x0035B3D4 File Offset: 0x003595D4
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr p1, int p2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref p1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.DebugDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600A255 RID: 41557 RVA: 0x0035B43C File Offset: 0x0035963C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379585, XrefRangeEnd = 379592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr p1, int p2, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref p1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.DebugDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600A256 RID: 41558 RVA: 0x0035B4E8 File Offset: 0x003596E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.DebugDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600A257 RID: 41559 RVA: 0x0035B544 File Offset: 0x00359744
			// Note: this type is marked as 'beforefieldinit'.
			static DebugDelegate()
			{
				Il2CppClassPointerStore<MidiKeyboard.DebugDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, "DebugDelegate");
				MidiKeyboard.DebugDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.DebugDelegate>.NativeClassPtr, 100688662);
				MidiKeyboard.DebugDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.DebugDelegate>.NativeClassPtr, 100688663);
				MidiKeyboard.DebugDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.DebugDelegate>.NativeClassPtr, 100688664);
				MidiKeyboard.DebugDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.DebugDelegate>.NativeClassPtr, 100688665);
			}

			// Token: 0x0600A258 RID: 41560 RVA: 0x000158D1 File Offset: 0x00013AD1
			public DebugDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600A259 RID: 41561 RVA: 0x0035B5B5 File Offset: 0x003597B5
			public static implicit operator MidiKeyboard.DebugDelegate(Action<IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MidiKeyboard.DebugDelegate>(A_0);
			}

			// Token: 0x0600A25A RID: 41562 RVA: 0x0035B5BD File Offset: 0x003597BD
			public static MidiKeyboard.DebugDelegate operator +(MidiKeyboard.DebugDelegate A_0, MidiKeyboard.DebugDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MidiKeyboard.DebugDelegate>();
			}

			// Token: 0x0600A25B RID: 41563 RVA: 0x0035B5CB File Offset: 0x003597CB
			public static MidiKeyboard.DebugDelegate operator -(MidiKeyboard.DebugDelegate A_0, MidiKeyboard.DebugDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MidiKeyboard.DebugDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04008303 RID: 33539
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04008304 RID: 33540
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_Int32_0;

			// Token: 0x04008305 RID: 33541
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_Int32_AsyncCallback_Object_0;

			// Token: 0x04008306 RID: 33542
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000398 RID: 920
		[ObfuscatedName("MidiPlayerTK.MidiKeyboard/<>c__DisplayClass17_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique : Object
		{
			// Token: 0x0600A25C RID: 41564 RVA: 0x0035B5DC File Offset: 0x003597DC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600A25D RID: 41565 RVA: 0x0035B628 File Offset: 0x00359828
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 379592, XrefRangeEnd = 379605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MPTK_PlayEvent_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeMethodInfoPtr__MPTK_PlayEvent_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600A25E RID: 41566 RVA: 0x0035B66C File Offset: 0x0035986C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique()
			{
				Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiKeyboard>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr);
				MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr, "device");
				MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr, "data");
				MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_evnt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr, "evnt");
				MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr, 100688666);
				MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeMethodInfoPtr__MPTK_PlayEvent_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique>.NativeClassPtr, 100688667);
			}

			// Token: 0x0600A25F RID: 41567 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700200B RID: 8203
			// (get) Token: 0x0600A260 RID: 41568 RVA: 0x0035B6FC File Offset: 0x003598FC
			// (set) Token: 0x0600A261 RID: 41569 RVA: 0x0035B724 File Offset: 0x00359924
			public unsafe int device
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_device);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_device)) = value;
				}
			}

			// Token: 0x1700200C RID: 8204
			// (get) Token: 0x0600A262 RID: 41570 RVA: 0x0035B748 File Offset: 0x00359948
			// (set) Token: 0x0600A263 RID: 41571 RVA: 0x0035B770 File Offset: 0x00359970
			public unsafe ulong data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_data);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_data)) = value;
				}
			}

			// Token: 0x1700200D RID: 8205
			// (get) Token: 0x0600A264 RID: 41572 RVA: 0x0035B794 File Offset: 0x00359994
			// (set) Token: 0x0600A265 RID: 41573 RVA: 0x0035B7C8 File Offset: 0x003599C8
			public unsafe MPTKEvent evnt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_evnt);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboard.ObjectCompilerGeneratedNPrivateSealedIndeUIdaMPevUnique.NativeFieldInfoPtr_evnt), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04008307 RID: 33543
			private static readonly IntPtr NativeFieldInfoPtr_device;

			// Token: 0x04008308 RID: 33544
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x04008309 RID: 33545
			private static readonly IntPtr NativeFieldInfoPtr_evnt;

			// Token: 0x0400830A RID: 33546
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400830B RID: 33547
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_PlayEvent_b__0_Internal_Void_0;
		}
	}
}
