using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001CF RID: 463
	public sealed class InstructionList : Object
	{
		// Token: 0x0600105A RID: 4186 RVA: 0x0005D414 File Offset: 0x0005B614
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 862599, RefRangeEnd = 862740, XrefRangeStart = 862596, XrefRangeEnd = 862599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(Instruction instruction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instruction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_Emit_Public_Void_Instruction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0005D470 File Offset: 0x0005B670
		[CallerCount(0)]
		public unsafe void UpdateStackDepth(Instruction instruction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instruction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_UpdateStackDepth_Private_Void_Instruction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0005D4CC File Offset: 0x0005B6CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862740, XrefRangeEnd = 862747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnEmit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_UnEmit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0005D510 File Offset: 0x0005B710
		public unsafe int Count
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 862748, RefRangeEnd = 862764, XrefRangeStart = 862747, XrefRangeEnd = 862748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0005D560 File Offset: 0x0005B760
		public unsafe int CurrentStackDepth
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_get_CurrentStackDepth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0005D5B0 File Offset: 0x0005B7B0
		public unsafe int CurrentContinuationsDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_get_CurrentContinuationsDepth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0005D600 File Offset: 0x0005B800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862764, XrefRangeEnd = 862768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Instruction GetInstruction(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_GetInstruction_Internal_Instruction_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0005D668 File Offset: 0x0005B868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862768, XrefRangeEnd = 862780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstructionArray ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_ToArray_Public_InstructionArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new InstructionArray(intPtr);
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0005D6B4 File Offset: 0x0005B8B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862780, XrefRangeEnd = 862781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoad(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoad_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0005D710 File Offset: 0x0005B910
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 862813, RefRangeEnd = 862817, XrefRangeStart = 862781, XrefRangeEnd = 862813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoad(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoad_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x0005D764 File Offset: 0x0005B964
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 862856, RefRangeEnd = 862870, XrefRangeStart = 862817, XrefRangeEnd = 862856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoad(Object value, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoad_Public_Void_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x0005D7D8 File Offset: 0x0005B9D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 862875, RefRangeEnd = 862879, XrefRangeStart = 862870, XrefRangeEnd = 862875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitDup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitDup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0005D81C File Offset: 0x0005BA1C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 862884, RefRangeEnd = 862889, XrefRangeStart = 862879, XrefRangeEnd = 862884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitPop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitPop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0005D860 File Offset: 0x0005BA60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 862900, RefRangeEnd = 862901, XrefRangeStart = 862889, XrefRangeEnd = 862900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchToBoxed(int index, int instructionIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instructionIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_SwitchToBoxed_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0005D8C8 File Offset: 0x0005BAC8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 862935, RefRangeEnd = 862947, XrefRangeStart = 862901, XrefRangeEnd = 862935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoadLocal(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoadLocal_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0005D91C File Offset: 0x0005BB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862947, XrefRangeEnd = 862952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoadLocalBoxed(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoadLocalBoxed_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0005D970 File Offset: 0x0005BB70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 862971, RefRangeEnd = 862974, XrefRangeStart = 862952, XrefRangeEnd = 862971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction LoadLocalBoxed(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_LoadLocalBoxed_Internal_Static_Instruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0005D9CC File Offset: 0x0005BBCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863008, RefRangeEnd = 863009, XrefRangeStart = 862974, XrefRangeEnd = 863008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoadLocalFromClosure(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoadLocalFromClosure_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0005DA20 File Offset: 0x0005BC20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863043, RefRangeEnd = 863044, XrefRangeStart = 863009, XrefRangeEnd = 863043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoadLocalFromClosureBoxed(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoadLocalFromClosureBoxed_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0005DA74 File Offset: 0x0005BC74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 863078, RefRangeEnd = 863081, XrefRangeStart = 863044, XrefRangeEnd = 863078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitAssignLocal(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitAssignLocal_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0005DAC8 File Offset: 0x0005BCC8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 863115, RefRangeEnd = 863127, XrefRangeStart = 863081, XrefRangeEnd = 863115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitStoreLocal(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitStoreLocal_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x0005DB1C File Offset: 0x0005BD1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863127, XrefRangeEnd = 863132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitAssignLocalBoxed(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitAssignLocalBoxed_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0005DB70 File Offset: 0x0005BD70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 863151, RefRangeEnd = 863154, XrefRangeStart = 863132, XrefRangeEnd = 863151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction AssignLocalBoxed(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_AssignLocalBoxed_Internal_Static_Instruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0005DBCC File Offset: 0x0005BDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863154, XrefRangeEnd = 863159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitStoreLocalBoxed(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitStoreLocalBoxed_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0005DC20 File Offset: 0x0005BE20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 863178, RefRangeEnd = 863181, XrefRangeStart = 863159, XrefRangeEnd = 863178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction StoreLocalBoxed(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_StoreLocalBoxed_Internal_Static_Instruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0005DC7C File Offset: 0x0005BE7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 863215, RefRangeEnd = 863218, XrefRangeStart = 863181, XrefRangeEnd = 863215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitAssignLocalToClosure(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitAssignLocalToClosure_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0005DCD0 File Offset: 0x0005BED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863218, XrefRangeEnd = 863224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitStoreLocalToClosure(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitStoreLocalToClosure_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0005DD24 File Offset: 0x0005BF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863224, XrefRangeEnd = 863245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitInitializeLocal(int index, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitInitializeLocal_Public_Void_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x0005DD90 File Offset: 0x0005BF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863245, XrefRangeEnd = 863254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitInitializeParameter(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitInitializeParameter_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0005DDE4 File Offset: 0x0005BFE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863254, XrefRangeEnd = 863258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Parameter(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_Parameter_Internal_Static_Instruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0005DE40 File Offset: 0x0005C040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863258, XrefRangeEnd = 863262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction ParameterBox(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_ParameterBox_Internal_Static_Instruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0005DE9C File Offset: 0x0005C09C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863262, XrefRangeEnd = 863266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction InitReference(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_InitReference_Internal_Static_Instruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0005DEF8 File Offset: 0x0005C0F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863270, RefRangeEnd = 863271, XrefRangeStart = 863266, XrefRangeEnd = 863270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction InitImmutableRefBox(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_InitImmutableRefBox_Internal_Static_Instruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x0005DF54 File Offset: 0x0005C154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863271, XrefRangeEnd = 863277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNewRuntimeVariables(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNewRuntimeVariables_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0005DFA8 File Offset: 0x0005C1A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863282, RefRangeEnd = 863283, XrefRangeStart = 863277, XrefRangeEnd = 863282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitGetArrayItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitGetArrayItem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0005DFEC File Offset: 0x0005C1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863283, XrefRangeEnd = 863288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitSetArrayItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitSetArrayItem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0005E030 File Offset: 0x0005C230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863288, XrefRangeEnd = 863294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNewArray(Type elementType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNewArray_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x0005E08C File Offset: 0x0005C28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863294, XrefRangeEnd = 863300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNewArrayBounds(Type elementType, int rank)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNewArrayBounds_Public_Void_Type_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0005E0F8 File Offset: 0x0005C2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863300, XrefRangeEnd = 863306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNewArrayInit(Type elementType, int elementCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNewArrayInit_Public_Void_Type_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0005E164 File Offset: 0x0005C364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863306, XrefRangeEnd = 863311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitAdd(Type type, bool @checked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref @checked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitAdd_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0005E1D0 File Offset: 0x0005C3D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863311, XrefRangeEnd = 863316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitSub(Type type, bool @checked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref @checked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitSub_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0005E23C File Offset: 0x0005C43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863316, XrefRangeEnd = 863321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitMul(Type type, bool @checked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref @checked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitMul_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0005E2A8 File Offset: 0x0005C4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863321, XrefRangeEnd = 863323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitDiv(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitDiv_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x0005E304 File Offset: 0x0005C504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863323, XrefRangeEnd = 863325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitModulo(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitModulo_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x0005E360 File Offset: 0x0005C560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863325, XrefRangeEnd = 863327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitExclusiveOr(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitExclusiveOr_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x0005E3BC File Offset: 0x0005C5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863327, XrefRangeEnd = 863329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitAnd(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitAnd_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0005E418 File Offset: 0x0005C618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863329, XrefRangeEnd = 863331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitOr(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitOr_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0005E474 File Offset: 0x0005C674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863331, XrefRangeEnd = 863333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLeftShift(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLeftShift_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x0005E4D0 File Offset: 0x0005C6D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863333, XrefRangeEnd = 863335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitRightShift(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitRightShift_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0005E52C File Offset: 0x0005C72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863335, XrefRangeEnd = 863337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEqual(Type type, bool liftedToNull = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEqual_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0005E598 File Offset: 0x0005C798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863337, XrefRangeEnd = 863339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNotEqual(Type type, bool liftedToNull = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNotEqual_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x0005E604 File Offset: 0x0005C804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863339, XrefRangeEnd = 863341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLessThan(Type type, bool liftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLessThan_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x0005E670 File Offset: 0x0005C870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863341, XrefRangeEnd = 863343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLessThanOrEqual(Type type, bool liftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLessThanOrEqual_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0005E6DC File Offset: 0x0005C8DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863343, XrefRangeEnd = 863345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitGreaterThan(Type type, bool liftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitGreaterThan_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x0005E748 File Offset: 0x0005C948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863345, XrefRangeEnd = 863347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitGreaterThanOrEqual(Type type, bool liftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitGreaterThanOrEqual_Public_Void_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x0005E7B4 File Offset: 0x0005C9B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863347, XrefRangeEnd = 863353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNumericConvertChecked(TypeCode from, TypeCode to, bool isLiftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref from;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNumericConvertChecked_Public_Void_TypeCode_TypeCode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x0005E830 File Offset: 0x0005CA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863353, XrefRangeEnd = 863359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNumericConvertUnchecked(TypeCode from, TypeCode to, bool isLiftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref from;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNumericConvertUnchecked_Public_Void_TypeCode_TypeCode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x0005E8AC File Offset: 0x0005CAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863359, XrefRangeEnd = 863365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitConvertToUnderlying(TypeCode to, bool isLiftedToNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref to;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitConvertToUnderlying_Public_Void_TypeCode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x0005E914 File Offset: 0x0005CB14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863365, XrefRangeEnd = 863367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCast(Type toType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitCast_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0005E970 File Offset: 0x0005CB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863367, XrefRangeEnd = 863373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCastToEnum(Type toType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitCastToEnum_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0005E9CC File Offset: 0x0005CBCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863373, XrefRangeEnd = 863379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCastReferenceToEnum(Type toType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitCastReferenceToEnum_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x0005EA28 File Offset: 0x0005CC28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863379, XrefRangeEnd = 863381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNot(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNot_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0005EA84 File Offset: 0x0005CC84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 863387, RefRangeEnd = 863390, XrefRangeStart = 863381, XrefRangeEnd = 863387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitDefaultValue(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitDefaultValue_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x0005EAE0 File Offset: 0x0005CCE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863390, XrefRangeEnd = 863396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNew(ConstructorInfo constructorInfo, Il2CppReferenceArray<ParameterInfo> parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNew_Public_Void_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x0005EB54 File Offset: 0x0005CD54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863396, XrefRangeEnd = 863402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitByRefNew(ConstructorInfo constructorInfo, Il2CppReferenceArray<ParameterInfo> parameters, Il2CppReferenceArray<ByRefUpdater> updaters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(updaters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitByRefNew_Public_Void_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_Il2CppReferenceArray_1_ByRefUpdater_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0005EBE0 File Offset: 0x0005CDE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863402, XrefRangeEnd = 863408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCreateDelegate(LightDelegateCreator creator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(creator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitCreateDelegate_Internal_Void_LightDelegateCreator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0005EC3C File Offset: 0x0005CE3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863413, RefRangeEnd = 863414, XrefRangeStart = 863408, XrefRangeEnd = 863413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitTypeEquals()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitTypeEquals_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0005EC80 File Offset: 0x0005CE80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863414, XrefRangeEnd = 863419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitArrayLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitArrayLength_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x0005ECC4 File Offset: 0x0005CEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863419, XrefRangeEnd = 863421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNegate(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNegate_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x0005ED20 File Offset: 0x0005CF20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863421, XrefRangeEnd = 863423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNegateChecked(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNegateChecked_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0005ED7C File Offset: 0x0005CF7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863423, XrefRangeEnd = 863425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitIncrement(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitIncrement_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0005EDD8 File Offset: 0x0005CFD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863425, XrefRangeEnd = 863427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitDecrement(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitDecrement_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0005EE34 File Offset: 0x0005D034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863427, XrefRangeEnd = 863433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitTypeIs(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitTypeIs_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0005EE90 File Offset: 0x0005D090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863433, XrefRangeEnd = 863439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitTypeAs(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitTypeAs_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0005EEEC File Offset: 0x0005D0EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863439, XrefRangeEnd = 863441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLoadField(FieldInfo field)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLoadField_Public_Void_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0005EF48 File Offset: 0x0005D148
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 863473, RefRangeEnd = 863475, XrefRangeStart = 863441, XrefRangeEnd = 863473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Instruction GetLoadField(FieldInfo field)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_GetLoadField_Private_Instruction_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0005EFB8 File Offset: 0x0005D1B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863475, XrefRangeEnd = 863486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitStoreField(FieldInfo field)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitStoreField_Public_Void_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0005F014 File Offset: 0x0005D214
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 863492, RefRangeEnd = 863498, XrefRangeStart = 863486, XrefRangeEnd = 863492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCall(MethodInfo method)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitCall_Public_Void_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0005F070 File Offset: 0x0005D270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863498, XrefRangeEnd = 863500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCall(MethodInfo method, Il2CppReferenceArray<ParameterInfo> parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0005F0E4 File Offset: 0x0005D2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863500, XrefRangeEnd = 863507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitByRefCall(MethodInfo method, Il2CppReferenceArray<ParameterInfo> parameters, Il2CppReferenceArray<ByRefUpdater> byrefArgs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(byrefArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitByRefCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_Il2CppReferenceArray_1_ByRefUpdater_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x0005F170 File Offset: 0x0005D370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863507, XrefRangeEnd = 863510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitNullableCall(MethodInfo method, Il2CppReferenceArray<ParameterInfo> parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitNullableCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0005F1E4 File Offset: 0x0005D3E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 863535, RefRangeEnd = 863537, XrefRangeStart = 863510, XrefRangeEnd = 863535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<RuntimeLabel> BuildRuntimeLabels()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_BuildRuntimeLabels_Private_Il2CppStructArray_1_RuntimeLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RuntimeLabel>>(intPtr3) : null;
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0005F23C File Offset: 0x0005D43C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 863551, RefRangeEnd = 863579, XrefRangeStart = 863537, XrefRangeEnd = 863551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BranchLabel MakeLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_MakeLabel_Public_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BranchLabel>(intPtr3) : null;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0005F294 File Offset: 0x0005D494
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 863590, RefRangeEnd = 863593, XrefRangeStart = 863579, XrefRangeEnd = 863590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixupBranch(int branchIndex, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref branchIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_FixupBranch_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0005F2FC File Offset: 0x0005D4FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863593, XrefRangeEnd = 863594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EnsureLabelIndex(BranchLabel label)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EnsureLabelIndex_Private_Int32_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0005F364 File Offset: 0x0005D564
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 863597, RefRangeEnd = 863599, XrefRangeStart = 863594, XrefRangeEnd = 863597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MarkRuntimeLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_MarkRuntimeLabel_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0005F3B4 File Offset: 0x0005D5B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863601, RefRangeEnd = 863602, XrefRangeStart = 863599, XrefRangeEnd = 863601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkLabel(BranchLabel label)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_MarkLabel_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0005F410 File Offset: 0x0005D610
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863609, RefRangeEnd = 863610, XrefRangeStart = 863602, XrefRangeEnd = 863609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitGoto(BranchLabel label, bool hasResult, bool hasValue, bool labelTargetGetsValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasResult;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref labelTargetGetsValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitGoto_Public_Void_BranchLabel_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0005F4A4 File Offset: 0x0005D6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863610, XrefRangeEnd = 863614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitBranch(OffsetInstruction instruction, BranchLabel label)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instruction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(label);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitBranch_Private_Void_OffsetInstruction_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0005F518 File Offset: 0x0005D718
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 863622, RefRangeEnd = 863625, XrefRangeStart = 863614, XrefRangeEnd = 863622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitBranch(BranchLabel label)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitBranch_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0005F574 File Offset: 0x0005D774
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 863633, RefRangeEnd = 863640, XrefRangeStart = 863625, XrefRangeEnd = 863633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitBranch(BranchLabel label, bool hasResult, bool hasValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasResult;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitBranch_Public_Void_BranchLabel_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0005F5F4 File Offset: 0x0005D7F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863648, RefRangeEnd = 863649, XrefRangeStart = 863640, XrefRangeEnd = 863648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitCoalescingBranch(BranchLabel leftNotNull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(leftNotNull);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitCoalescingBranch_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0005F650 File Offset: 0x0005D850
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 863657, RefRangeEnd = 863665, XrefRangeStart = 863649, XrefRangeEnd = 863657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitBranchTrue(BranchLabel elseLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elseLabel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitBranchTrue_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0005F6AC File Offset: 0x0005D8AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 863673, RefRangeEnd = 863677, XrefRangeStart = 863665, XrefRangeEnd = 863673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitBranchFalse(BranchLabel elseLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elseLabel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitBranchFalse_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0005F708 File Offset: 0x0005D908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863677, XrefRangeEnd = 863682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitThrow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitThrow_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0005F74C File Offset: 0x0005D94C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863682, XrefRangeEnd = 863687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitThrowVoid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitThrowVoid_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0005F790 File Offset: 0x0005D990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863687, XrefRangeEnd = 863692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitRethrow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitRethrow_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0005F7D4 File Offset: 0x0005D9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863692, XrefRangeEnd = 863697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitRethrowVoid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitRethrowVoid_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0005F818 File Offset: 0x0005DA18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863697, XrefRangeEnd = 863701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEnterTryFinally(BranchLabel finallyStartLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(finallyStartLabel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterTryFinally_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0005F874 File Offset: 0x0005DA74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863701, XrefRangeEnd = 863703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEnterTryCatch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterTryCatch_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0005F8B8 File Offset: 0x0005DAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863703, XrefRangeEnd = 863709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnterTryFaultInstruction EmitEnterTryFault(BranchLabel tryEnd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tryEnd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterTryFault_Public_EnterTryFaultInstruction_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnterTryFaultInstruction>(intPtr3) : null;
			}
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0005F928 File Offset: 0x0005DB28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863709, XrefRangeEnd = 863716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEnterFinally(BranchLabel finallyStartLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(finallyStartLabel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterFinally_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0005F984 File Offset: 0x0005DB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863716, XrefRangeEnd = 863721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLeaveFinally()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLeaveFinally_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0005F9C8 File Offset: 0x0005DBC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863721, XrefRangeEnd = 863728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEnterFault(BranchLabel faultStartLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(faultStartLabel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterFault_Public_Void_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0005FA24 File Offset: 0x0005DC24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863728, XrefRangeEnd = 863733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLeaveFault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLeaveFault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0005FA68 File Offset: 0x0005DC68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863738, RefRangeEnd = 863739, XrefRangeStart = 863733, XrefRangeEnd = 863738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEnterExceptionFilter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterExceptionFilter_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0005FAAC File Offset: 0x0005DCAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863744, RefRangeEnd = 863745, XrefRangeStart = 863739, XrefRangeEnd = 863744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLeaveExceptionFilter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLeaveExceptionFilter_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0005FAF0 File Offset: 0x0005DCF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863750, RefRangeEnd = 863751, XrefRangeStart = 863745, XrefRangeEnd = 863750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEnterExceptionHandlerNonVoid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterExceptionHandlerNonVoid_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0005FB34 File Offset: 0x0005DD34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863756, RefRangeEnd = 863757, XrefRangeStart = 863751, XrefRangeEnd = 863756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitEnterExceptionHandlerVoid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitEnterExceptionHandlerVoid_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0005FB78 File Offset: 0x0005DD78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863764, RefRangeEnd = 863765, XrefRangeStart = 863757, XrefRangeEnd = 863764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitLeaveExceptionHandler(bool hasValue, BranchLabel tryExpressionEndLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hasValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tryExpressionEndLabel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitLeaveExceptionHandler_Public_Void_Boolean_BranchLabel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0005FBE4 File Offset: 0x0005DDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863765, XrefRangeEnd = 863769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitIntSwitch<T>(Dictionary<T, int> cases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.MethodInfoStoreGeneric_EmitIntSwitch_Public_Void_Dictionary_2_T_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0005FC40 File Offset: 0x0005DE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863769, XrefRangeEnd = 863775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitStringSwitch(Dictionary<string, int> cases, StrongBox<int> nullCase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cases);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullCase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr_EmitStringSwitch_Public_Void_Dictionary_2_String_Int32_StrongBox_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0005FCB4 File Offset: 0x0005DEB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863775, XrefRangeEnd = 863784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstructionList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstructionList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0005FD00 File Offset: 0x0005DF00
		// Note: this type is marked as 'beforefieldinit'.
		static InstructionList()
		{
			Il2CppClassPointerStore<InstructionList>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "InstructionList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstructionList>.NativeClassPtr);
			InstructionList.NativeFieldInfoPtr__instructions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_instructions");
			InstructionList.NativeFieldInfoPtr__objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_objects");
			InstructionList.NativeFieldInfoPtr__currentStackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_currentStackDepth");
			InstructionList.NativeFieldInfoPtr__maxStackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_maxStackDepth");
			InstructionList.NativeFieldInfoPtr__currentContinuationsDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_currentContinuationsDepth");
			InstructionList.NativeFieldInfoPtr__maxContinuationDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_maxContinuationDepth");
			InstructionList.NativeFieldInfoPtr__runtimeLabelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_runtimeLabelCount");
			InstructionList.NativeFieldInfoPtr__labels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_labels");
			InstructionList.NativeFieldInfoPtr__debugCookies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "_debugCookies");
			InstructionList.NativeFieldInfoPtr_s_null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_null");
			InstructionList.NativeFieldInfoPtr_s_true = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_true");
			InstructionList.NativeFieldInfoPtr_s_false = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_false");
			InstructionList.NativeFieldInfoPtr_s_Ints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_Ints");
			InstructionList.NativeFieldInfoPtr_s_loadObjectCached = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_loadObjectCached");
			InstructionList.NativeFieldInfoPtr_s_loadLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_loadLocal");
			InstructionList.NativeFieldInfoPtr_s_loadLocalBoxed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_loadLocalBoxed");
			InstructionList.NativeFieldInfoPtr_s_loadLocalFromClosure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_loadLocalFromClosure");
			InstructionList.NativeFieldInfoPtr_s_loadLocalFromClosureBoxed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_loadLocalFromClosureBoxed");
			InstructionList.NativeFieldInfoPtr_s_assignLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_assignLocal");
			InstructionList.NativeFieldInfoPtr_s_storeLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_storeLocal");
			InstructionList.NativeFieldInfoPtr_s_assignLocalBoxed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_assignLocalBoxed");
			InstructionList.NativeFieldInfoPtr_s_storeLocalBoxed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_storeLocalBoxed");
			InstructionList.NativeFieldInfoPtr_s_assignLocalToClosure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_assignLocalToClosure");
			InstructionList.NativeFieldInfoPtr_s_loadFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_loadFields");
			InstructionList.NativeFieldInfoPtr_s_emptyRuntimeLabels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "s_emptyRuntimeLabels");
			InstructionList.NativeMethodInfoPtr_Emit_Public_Void_Instruction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665364);
			InstructionList.NativeMethodInfoPtr_UpdateStackDepth_Private_Void_Instruction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665365);
			InstructionList.NativeMethodInfoPtr_UnEmit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665366);
			InstructionList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665367);
			InstructionList.NativeMethodInfoPtr_get_CurrentStackDepth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665368);
			InstructionList.NativeMethodInfoPtr_get_CurrentContinuationsDepth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665369);
			InstructionList.NativeMethodInfoPtr_GetInstruction_Internal_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665370);
			InstructionList.NativeMethodInfoPtr_ToArray_Public_InstructionArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665371);
			InstructionList.NativeMethodInfoPtr_EmitLoad_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665372);
			InstructionList.NativeMethodInfoPtr_EmitLoad_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665373);
			InstructionList.NativeMethodInfoPtr_EmitLoad_Public_Void_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665374);
			InstructionList.NativeMethodInfoPtr_EmitDup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665375);
			InstructionList.NativeMethodInfoPtr_EmitPop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665376);
			InstructionList.NativeMethodInfoPtr_SwitchToBoxed_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665377);
			InstructionList.NativeMethodInfoPtr_EmitLoadLocal_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665378);
			InstructionList.NativeMethodInfoPtr_EmitLoadLocalBoxed_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665379);
			InstructionList.NativeMethodInfoPtr_LoadLocalBoxed_Internal_Static_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665380);
			InstructionList.NativeMethodInfoPtr_EmitLoadLocalFromClosure_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665381);
			InstructionList.NativeMethodInfoPtr_EmitLoadLocalFromClosureBoxed_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665382);
			InstructionList.NativeMethodInfoPtr_EmitAssignLocal_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665383);
			InstructionList.NativeMethodInfoPtr_EmitStoreLocal_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665384);
			InstructionList.NativeMethodInfoPtr_EmitAssignLocalBoxed_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665385);
			InstructionList.NativeMethodInfoPtr_AssignLocalBoxed_Internal_Static_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665386);
			InstructionList.NativeMethodInfoPtr_EmitStoreLocalBoxed_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665387);
			InstructionList.NativeMethodInfoPtr_StoreLocalBoxed_Internal_Static_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665388);
			InstructionList.NativeMethodInfoPtr_EmitAssignLocalToClosure_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665389);
			InstructionList.NativeMethodInfoPtr_EmitStoreLocalToClosure_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665390);
			InstructionList.NativeMethodInfoPtr_EmitInitializeLocal_Public_Void_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665391);
			InstructionList.NativeMethodInfoPtr_EmitInitializeParameter_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665392);
			InstructionList.NativeMethodInfoPtr_Parameter_Internal_Static_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665393);
			InstructionList.NativeMethodInfoPtr_ParameterBox_Internal_Static_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665394);
			InstructionList.NativeMethodInfoPtr_InitReference_Internal_Static_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665395);
			InstructionList.NativeMethodInfoPtr_InitImmutableRefBox_Internal_Static_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665396);
			InstructionList.NativeMethodInfoPtr_EmitNewRuntimeVariables_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665397);
			InstructionList.NativeMethodInfoPtr_EmitGetArrayItem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665398);
			InstructionList.NativeMethodInfoPtr_EmitSetArrayItem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665399);
			InstructionList.NativeMethodInfoPtr_EmitNewArray_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665400);
			InstructionList.NativeMethodInfoPtr_EmitNewArrayBounds_Public_Void_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665401);
			InstructionList.NativeMethodInfoPtr_EmitNewArrayInit_Public_Void_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665402);
			InstructionList.NativeMethodInfoPtr_EmitAdd_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665403);
			InstructionList.NativeMethodInfoPtr_EmitSub_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665404);
			InstructionList.NativeMethodInfoPtr_EmitMul_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665405);
			InstructionList.NativeMethodInfoPtr_EmitDiv_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665406);
			InstructionList.NativeMethodInfoPtr_EmitModulo_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665407);
			InstructionList.NativeMethodInfoPtr_EmitExclusiveOr_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665408);
			InstructionList.NativeMethodInfoPtr_EmitAnd_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665409);
			InstructionList.NativeMethodInfoPtr_EmitOr_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665410);
			InstructionList.NativeMethodInfoPtr_EmitLeftShift_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665411);
			InstructionList.NativeMethodInfoPtr_EmitRightShift_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665412);
			InstructionList.NativeMethodInfoPtr_EmitEqual_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665413);
			InstructionList.NativeMethodInfoPtr_EmitNotEqual_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665414);
			InstructionList.NativeMethodInfoPtr_EmitLessThan_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665415);
			InstructionList.NativeMethodInfoPtr_EmitLessThanOrEqual_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665416);
			InstructionList.NativeMethodInfoPtr_EmitGreaterThan_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665417);
			InstructionList.NativeMethodInfoPtr_EmitGreaterThanOrEqual_Public_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665418);
			InstructionList.NativeMethodInfoPtr_EmitNumericConvertChecked_Public_Void_TypeCode_TypeCode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665419);
			InstructionList.NativeMethodInfoPtr_EmitNumericConvertUnchecked_Public_Void_TypeCode_TypeCode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665420);
			InstructionList.NativeMethodInfoPtr_EmitConvertToUnderlying_Public_Void_TypeCode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665421);
			InstructionList.NativeMethodInfoPtr_EmitCast_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665422);
			InstructionList.NativeMethodInfoPtr_EmitCastToEnum_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665423);
			InstructionList.NativeMethodInfoPtr_EmitCastReferenceToEnum_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665424);
			InstructionList.NativeMethodInfoPtr_EmitNot_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665425);
			InstructionList.NativeMethodInfoPtr_EmitDefaultValue_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665426);
			InstructionList.NativeMethodInfoPtr_EmitNew_Public_Void_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665427);
			InstructionList.NativeMethodInfoPtr_EmitByRefNew_Public_Void_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_Il2CppReferenceArray_1_ByRefUpdater_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665428);
			InstructionList.NativeMethodInfoPtr_EmitCreateDelegate_Internal_Void_LightDelegateCreator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665429);
			InstructionList.NativeMethodInfoPtr_EmitTypeEquals_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665430);
			InstructionList.NativeMethodInfoPtr_EmitArrayLength_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665431);
			InstructionList.NativeMethodInfoPtr_EmitNegate_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665432);
			InstructionList.NativeMethodInfoPtr_EmitNegateChecked_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665433);
			InstructionList.NativeMethodInfoPtr_EmitIncrement_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665434);
			InstructionList.NativeMethodInfoPtr_EmitDecrement_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665435);
			InstructionList.NativeMethodInfoPtr_EmitTypeIs_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665436);
			InstructionList.NativeMethodInfoPtr_EmitTypeAs_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665437);
			InstructionList.NativeMethodInfoPtr_EmitLoadField_Public_Void_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665438);
			InstructionList.NativeMethodInfoPtr_GetLoadField_Private_Instruction_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665439);
			InstructionList.NativeMethodInfoPtr_EmitStoreField_Public_Void_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665440);
			InstructionList.NativeMethodInfoPtr_EmitCall_Public_Void_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665441);
			InstructionList.NativeMethodInfoPtr_EmitCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665442);
			InstructionList.NativeMethodInfoPtr_EmitByRefCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_Il2CppReferenceArray_1_ByRefUpdater_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665443);
			InstructionList.NativeMethodInfoPtr_EmitNullableCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665444);
			InstructionList.NativeMethodInfoPtr_BuildRuntimeLabels_Private_Il2CppStructArray_1_RuntimeLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665445);
			InstructionList.NativeMethodInfoPtr_MakeLabel_Public_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665446);
			InstructionList.NativeMethodInfoPtr_FixupBranch_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665447);
			InstructionList.NativeMethodInfoPtr_EnsureLabelIndex_Private_Int32_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665448);
			InstructionList.NativeMethodInfoPtr_MarkRuntimeLabel_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665449);
			InstructionList.NativeMethodInfoPtr_MarkLabel_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665450);
			InstructionList.NativeMethodInfoPtr_EmitGoto_Public_Void_BranchLabel_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665451);
			InstructionList.NativeMethodInfoPtr_EmitBranch_Private_Void_OffsetInstruction_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665452);
			InstructionList.NativeMethodInfoPtr_EmitBranch_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665453);
			InstructionList.NativeMethodInfoPtr_EmitBranch_Public_Void_BranchLabel_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665454);
			InstructionList.NativeMethodInfoPtr_EmitCoalescingBranch_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665455);
			InstructionList.NativeMethodInfoPtr_EmitBranchTrue_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665456);
			InstructionList.NativeMethodInfoPtr_EmitBranchFalse_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665457);
			InstructionList.NativeMethodInfoPtr_EmitThrow_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665458);
			InstructionList.NativeMethodInfoPtr_EmitThrowVoid_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665459);
			InstructionList.NativeMethodInfoPtr_EmitRethrow_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665460);
			InstructionList.NativeMethodInfoPtr_EmitRethrowVoid_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665461);
			InstructionList.NativeMethodInfoPtr_EmitEnterTryFinally_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665462);
			InstructionList.NativeMethodInfoPtr_EmitEnterTryCatch_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665463);
			InstructionList.NativeMethodInfoPtr_EmitEnterTryFault_Public_EnterTryFaultInstruction_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665464);
			InstructionList.NativeMethodInfoPtr_EmitEnterFinally_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665465);
			InstructionList.NativeMethodInfoPtr_EmitLeaveFinally_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665466);
			InstructionList.NativeMethodInfoPtr_EmitEnterFault_Public_Void_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665467);
			InstructionList.NativeMethodInfoPtr_EmitLeaveFault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665468);
			InstructionList.NativeMethodInfoPtr_EmitEnterExceptionFilter_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665469);
			InstructionList.NativeMethodInfoPtr_EmitLeaveExceptionFilter_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665470);
			InstructionList.NativeMethodInfoPtr_EmitEnterExceptionHandlerNonVoid_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665471);
			InstructionList.NativeMethodInfoPtr_EmitEnterExceptionHandlerVoid_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665472);
			InstructionList.NativeMethodInfoPtr_EmitLeaveExceptionHandler_Public_Void_Boolean_BranchLabel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665473);
			InstructionList.NativeMethodInfoPtr_EmitIntSwitch_Public_Void_Dictionary_2_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665474);
			InstructionList.NativeMethodInfoPtr_EmitStringSwitch_Public_Void_Dictionary_2_String_Int32_StrongBox_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665475);
			InstructionList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, 100665476);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00002075 File Offset: 0x00000275
		public InstructionList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x000607F8 File Offset: 0x0005E9F8
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x0006082C File Offset: 0x0005EA2C
		public unsafe List<Instruction> _instructions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__instructions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Instruction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__instructions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00060854 File Offset: 0x0005EA54
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x00060888 File Offset: 0x0005EA88
		public unsafe List<Object> _objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x000608B0 File Offset: 0x0005EAB0
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x000608D8 File Offset: 0x0005EAD8
		public unsafe int _currentStackDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__currentStackDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__currentStackDepth)) = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x000608FC File Offset: 0x0005EAFC
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x00060924 File Offset: 0x0005EB24
		public unsafe int _maxStackDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__maxStackDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__maxStackDepth)) = value;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x00060948 File Offset: 0x0005EB48
		// (set) Token: 0x060010D6 RID: 4310 RVA: 0x00060970 File Offset: 0x0005EB70
		public unsafe int _currentContinuationsDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__currentContinuationsDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__currentContinuationsDepth)) = value;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x00060994 File Offset: 0x0005EB94
		// (set) Token: 0x060010D8 RID: 4312 RVA: 0x000609BC File Offset: 0x0005EBBC
		public unsafe int _maxContinuationDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__maxContinuationDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__maxContinuationDepth)) = value;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x000609E0 File Offset: 0x0005EBE0
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x00060A08 File Offset: 0x0005EC08
		public unsafe int _runtimeLabelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__runtimeLabelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__runtimeLabelCount)) = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x00060A2C File Offset: 0x0005EC2C
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x00060A60 File Offset: 0x0005EC60
		public unsafe List<BranchLabel> _labels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__labels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BranchLabel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__labels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x00060A88 File Offset: 0x0005EC88
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x00060ABC File Offset: 0x0005ECBC
		public unsafe List<KeyValuePair<int, Object>> _debugCookies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__debugCookies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<KeyValuePair<int, Object>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.NativeFieldInfoPtr__debugCookies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x00060AE4 File Offset: 0x0005ECE4
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x00060B0F File Offset: 0x0005ED0F
		public unsafe static Instruction s_null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_null, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_null, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x00060B24 File Offset: 0x0005ED24
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x00060B4F File Offset: 0x0005ED4F
		public unsafe static Instruction s_true
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_true, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_true, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x00060B64 File Offset: 0x0005ED64
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x00060B8F File Offset: 0x0005ED8F
		public unsafe static Instruction s_false
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_false, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_false, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x00060BA4 File Offset: 0x0005EDA4
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x00060BCF File Offset: 0x0005EDCF
		public unsafe static Il2CppReferenceArray<Instruction> s_Ints
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_Ints, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_Ints, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x00060BE4 File Offset: 0x0005EDE4
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x00060C0F File Offset: 0x0005EE0F
		public unsafe static Il2CppReferenceArray<Instruction> s_loadObjectCached
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_loadObjectCached, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_loadObjectCached, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x00060C24 File Offset: 0x0005EE24
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x00060C4F File Offset: 0x0005EE4F
		public unsafe static Il2CppReferenceArray<Instruction> s_loadLocal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_loadLocal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_loadLocal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x00060C64 File Offset: 0x0005EE64
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x00060C8F File Offset: 0x0005EE8F
		public unsafe static Il2CppReferenceArray<Instruction> s_loadLocalBoxed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_loadLocalBoxed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_loadLocalBoxed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x00060CA4 File Offset: 0x0005EEA4
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x00060CCF File Offset: 0x0005EECF
		public unsafe static Il2CppReferenceArray<Instruction> s_loadLocalFromClosure
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_loadLocalFromClosure, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_loadLocalFromClosure, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x00060CE4 File Offset: 0x0005EEE4
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x00060D0F File Offset: 0x0005EF0F
		public unsafe static Il2CppReferenceArray<Instruction> s_loadLocalFromClosureBoxed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_loadLocalFromClosureBoxed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_loadLocalFromClosureBoxed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x00060D24 File Offset: 0x0005EF24
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x00060D4F File Offset: 0x0005EF4F
		public unsafe static Il2CppReferenceArray<Instruction> s_assignLocal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_assignLocal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_assignLocal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x00060D64 File Offset: 0x0005EF64
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x00060D8F File Offset: 0x0005EF8F
		public unsafe static Il2CppReferenceArray<Instruction> s_storeLocal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_storeLocal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_storeLocal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x00060DA4 File Offset: 0x0005EFA4
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x00060DCF File Offset: 0x0005EFCF
		public unsafe static Il2CppReferenceArray<Instruction> s_assignLocalBoxed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_assignLocalBoxed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_assignLocalBoxed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x00060DE4 File Offset: 0x0005EFE4
		// (set) Token: 0x060010F8 RID: 4344 RVA: 0x00060E0F File Offset: 0x0005F00F
		public unsafe static Il2CppReferenceArray<Instruction> s_storeLocalBoxed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_storeLocalBoxed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_storeLocalBoxed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x00060E24 File Offset: 0x0005F024
		// (set) Token: 0x060010FA RID: 4346 RVA: 0x00060E4F File Offset: 0x0005F04F
		public unsafe static Il2CppReferenceArray<Instruction> s_assignLocalToClosure
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_assignLocalToClosure, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_assignLocalToClosure, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x00060E64 File Offset: 0x0005F064
		// (set) Token: 0x060010FC RID: 4348 RVA: 0x00060E8F File Offset: 0x0005F08F
		public unsafe static Dictionary<FieldInfo, Instruction> s_loadFields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_loadFields, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<FieldInfo, Instruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_loadFields, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x00060EA4 File Offset: 0x0005F0A4
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x00060ECF File Offset: 0x0005F0CF
		public unsafe static Il2CppStructArray<RuntimeLabel> s_emptyRuntimeLabels
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InstructionList.NativeFieldInfoPtr_s_emptyRuntimeLabels, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RuntimeLabel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InstructionList.NativeFieldInfoPtr_s_emptyRuntimeLabels, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeFieldInfoPtr__instructions;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeFieldInfoPtr__objects;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeFieldInfoPtr__currentStackDepth;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeFieldInfoPtr__maxStackDepth;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeFieldInfoPtr__currentContinuationsDepth;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeFieldInfoPtr__maxContinuationDepth;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeFieldInfoPtr__runtimeLabelCount;

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeFieldInfoPtr__labels;

		// Token: 0x04000B62 RID: 2914
		private static readonly IntPtr NativeFieldInfoPtr__debugCookies;

		// Token: 0x04000B63 RID: 2915
		private static readonly IntPtr NativeFieldInfoPtr_s_null;

		// Token: 0x04000B64 RID: 2916
		private static readonly IntPtr NativeFieldInfoPtr_s_true;

		// Token: 0x04000B65 RID: 2917
		private static readonly IntPtr NativeFieldInfoPtr_s_false;

		// Token: 0x04000B66 RID: 2918
		private static readonly IntPtr NativeFieldInfoPtr_s_Ints;

		// Token: 0x04000B67 RID: 2919
		private static readonly IntPtr NativeFieldInfoPtr_s_loadObjectCached;

		// Token: 0x04000B68 RID: 2920
		private static readonly IntPtr NativeFieldInfoPtr_s_loadLocal;

		// Token: 0x04000B69 RID: 2921
		private static readonly IntPtr NativeFieldInfoPtr_s_loadLocalBoxed;

		// Token: 0x04000B6A RID: 2922
		private static readonly IntPtr NativeFieldInfoPtr_s_loadLocalFromClosure;

		// Token: 0x04000B6B RID: 2923
		private static readonly IntPtr NativeFieldInfoPtr_s_loadLocalFromClosureBoxed;

		// Token: 0x04000B6C RID: 2924
		private static readonly IntPtr NativeFieldInfoPtr_s_assignLocal;

		// Token: 0x04000B6D RID: 2925
		private static readonly IntPtr NativeFieldInfoPtr_s_storeLocal;

		// Token: 0x04000B6E RID: 2926
		private static readonly IntPtr NativeFieldInfoPtr_s_assignLocalBoxed;

		// Token: 0x04000B6F RID: 2927
		private static readonly IntPtr NativeFieldInfoPtr_s_storeLocalBoxed;

		// Token: 0x04000B70 RID: 2928
		private static readonly IntPtr NativeFieldInfoPtr_s_assignLocalToClosure;

		// Token: 0x04000B71 RID: 2929
		private static readonly IntPtr NativeFieldInfoPtr_s_loadFields;

		// Token: 0x04000B72 RID: 2930
		private static readonly IntPtr NativeFieldInfoPtr_s_emptyRuntimeLabels;

		// Token: 0x04000B73 RID: 2931
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Public_Void_Instruction_0;

		// Token: 0x04000B74 RID: 2932
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStackDepth_Private_Void_Instruction_0;

		// Token: 0x04000B75 RID: 2933
		private static readonly IntPtr NativeMethodInfoPtr_UnEmit_Public_Void_0;

		// Token: 0x04000B76 RID: 2934
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04000B77 RID: 2935
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentStackDepth_Public_get_Int32_0;

		// Token: 0x04000B78 RID: 2936
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentContinuationsDepth_Public_get_Int32_0;

		// Token: 0x04000B79 RID: 2937
		private static readonly IntPtr NativeMethodInfoPtr_GetInstruction_Internal_Instruction_Int32_0;

		// Token: 0x04000B7A RID: 2938
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_InstructionArray_0;

		// Token: 0x04000B7B RID: 2939
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoad_Public_Void_Object_0;

		// Token: 0x04000B7C RID: 2940
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoad_Public_Void_Boolean_0;

		// Token: 0x04000B7D RID: 2941
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoad_Public_Void_Object_Type_0;

		// Token: 0x04000B7E RID: 2942
		private static readonly IntPtr NativeMethodInfoPtr_EmitDup_Public_Void_0;

		// Token: 0x04000B7F RID: 2943
		private static readonly IntPtr NativeMethodInfoPtr_EmitPop_Public_Void_0;

		// Token: 0x04000B80 RID: 2944
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToBoxed_Internal_Void_Int32_Int32_0;

		// Token: 0x04000B81 RID: 2945
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoadLocal_Public_Void_Int32_0;

		// Token: 0x04000B82 RID: 2946
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoadLocalBoxed_Public_Void_Int32_0;

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeMethodInfoPtr_LoadLocalBoxed_Internal_Static_Instruction_Int32_0;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoadLocalFromClosure_Public_Void_Int32_0;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoadLocalFromClosureBoxed_Public_Void_Int32_0;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeMethodInfoPtr_EmitAssignLocal_Public_Void_Int32_0;

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeMethodInfoPtr_EmitStoreLocal_Public_Void_Int32_0;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeMethodInfoPtr_EmitAssignLocalBoxed_Public_Void_Int32_0;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeMethodInfoPtr_AssignLocalBoxed_Internal_Static_Instruction_Int32_0;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeMethodInfoPtr_EmitStoreLocalBoxed_Public_Void_Int32_0;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_StoreLocalBoxed_Internal_Static_Instruction_Int32_0;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeMethodInfoPtr_EmitAssignLocalToClosure_Public_Void_Int32_0;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeMethodInfoPtr_EmitStoreLocalToClosure_Public_Void_Int32_0;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_EmitInitializeLocal_Public_Void_Int32_Type_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_EmitInitializeParameter_Internal_Void_Int32_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr_Parameter_Internal_Static_Instruction_Int32_0;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeMethodInfoPtr_ParameterBox_Internal_Static_Instruction_Int32_0;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeMethodInfoPtr_InitReference_Internal_Static_Instruction_Int32_0;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeMethodInfoPtr_InitImmutableRefBox_Internal_Static_Instruction_Int32_0;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeMethodInfoPtr_EmitNewRuntimeVariables_Public_Void_Int32_0;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeMethodInfoPtr_EmitGetArrayItem_Public_Void_0;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeMethodInfoPtr_EmitSetArrayItem_Public_Void_0;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeMethodInfoPtr_EmitNewArray_Public_Void_Type_0;

		// Token: 0x04000B98 RID: 2968
		private static readonly IntPtr NativeMethodInfoPtr_EmitNewArrayBounds_Public_Void_Type_Int32_0;

		// Token: 0x04000B99 RID: 2969
		private static readonly IntPtr NativeMethodInfoPtr_EmitNewArrayInit_Public_Void_Type_Int32_0;

		// Token: 0x04000B9A RID: 2970
		private static readonly IntPtr NativeMethodInfoPtr_EmitAdd_Public_Void_Type_Boolean_0;

		// Token: 0x04000B9B RID: 2971
		private static readonly IntPtr NativeMethodInfoPtr_EmitSub_Public_Void_Type_Boolean_0;

		// Token: 0x04000B9C RID: 2972
		private static readonly IntPtr NativeMethodInfoPtr_EmitMul_Public_Void_Type_Boolean_0;

		// Token: 0x04000B9D RID: 2973
		private static readonly IntPtr NativeMethodInfoPtr_EmitDiv_Public_Void_Type_0;

		// Token: 0x04000B9E RID: 2974
		private static readonly IntPtr NativeMethodInfoPtr_EmitModulo_Public_Void_Type_0;

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeMethodInfoPtr_EmitExclusiveOr_Public_Void_Type_0;

		// Token: 0x04000BA0 RID: 2976
		private static readonly IntPtr NativeMethodInfoPtr_EmitAnd_Public_Void_Type_0;

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeMethodInfoPtr_EmitOr_Public_Void_Type_0;

		// Token: 0x04000BA2 RID: 2978
		private static readonly IntPtr NativeMethodInfoPtr_EmitLeftShift_Public_Void_Type_0;

		// Token: 0x04000BA3 RID: 2979
		private static readonly IntPtr NativeMethodInfoPtr_EmitRightShift_Public_Void_Type_0;

		// Token: 0x04000BA4 RID: 2980
		private static readonly IntPtr NativeMethodInfoPtr_EmitEqual_Public_Void_Type_Boolean_0;

		// Token: 0x04000BA5 RID: 2981
		private static readonly IntPtr NativeMethodInfoPtr_EmitNotEqual_Public_Void_Type_Boolean_0;

		// Token: 0x04000BA6 RID: 2982
		private static readonly IntPtr NativeMethodInfoPtr_EmitLessThan_Public_Void_Type_Boolean_0;

		// Token: 0x04000BA7 RID: 2983
		private static readonly IntPtr NativeMethodInfoPtr_EmitLessThanOrEqual_Public_Void_Type_Boolean_0;

		// Token: 0x04000BA8 RID: 2984
		private static readonly IntPtr NativeMethodInfoPtr_EmitGreaterThan_Public_Void_Type_Boolean_0;

		// Token: 0x04000BA9 RID: 2985
		private static readonly IntPtr NativeMethodInfoPtr_EmitGreaterThanOrEqual_Public_Void_Type_Boolean_0;

		// Token: 0x04000BAA RID: 2986
		private static readonly IntPtr NativeMethodInfoPtr_EmitNumericConvertChecked_Public_Void_TypeCode_TypeCode_Boolean_0;

		// Token: 0x04000BAB RID: 2987
		private static readonly IntPtr NativeMethodInfoPtr_EmitNumericConvertUnchecked_Public_Void_TypeCode_TypeCode_Boolean_0;

		// Token: 0x04000BAC RID: 2988
		private static readonly IntPtr NativeMethodInfoPtr_EmitConvertToUnderlying_Public_Void_TypeCode_Boolean_0;

		// Token: 0x04000BAD RID: 2989
		private static readonly IntPtr NativeMethodInfoPtr_EmitCast_Public_Void_Type_0;

		// Token: 0x04000BAE RID: 2990
		private static readonly IntPtr NativeMethodInfoPtr_EmitCastToEnum_Public_Void_Type_0;

		// Token: 0x04000BAF RID: 2991
		private static readonly IntPtr NativeMethodInfoPtr_EmitCastReferenceToEnum_Public_Void_Type_0;

		// Token: 0x04000BB0 RID: 2992
		private static readonly IntPtr NativeMethodInfoPtr_EmitNot_Public_Void_Type_0;

		// Token: 0x04000BB1 RID: 2993
		private static readonly IntPtr NativeMethodInfoPtr_EmitDefaultValue_Public_Void_Type_0;

		// Token: 0x04000BB2 RID: 2994
		private static readonly IntPtr NativeMethodInfoPtr_EmitNew_Public_Void_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000BB3 RID: 2995
		private static readonly IntPtr NativeMethodInfoPtr_EmitByRefNew_Public_Void_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_Il2CppReferenceArray_1_ByRefUpdater_0;

		// Token: 0x04000BB4 RID: 2996
		private static readonly IntPtr NativeMethodInfoPtr_EmitCreateDelegate_Internal_Void_LightDelegateCreator_0;

		// Token: 0x04000BB5 RID: 2997
		private static readonly IntPtr NativeMethodInfoPtr_EmitTypeEquals_Public_Void_0;

		// Token: 0x04000BB6 RID: 2998
		private static readonly IntPtr NativeMethodInfoPtr_EmitArrayLength_Public_Void_0;

		// Token: 0x04000BB7 RID: 2999
		private static readonly IntPtr NativeMethodInfoPtr_EmitNegate_Public_Void_Type_0;

		// Token: 0x04000BB8 RID: 3000
		private static readonly IntPtr NativeMethodInfoPtr_EmitNegateChecked_Public_Void_Type_0;

		// Token: 0x04000BB9 RID: 3001
		private static readonly IntPtr NativeMethodInfoPtr_EmitIncrement_Public_Void_Type_0;

		// Token: 0x04000BBA RID: 3002
		private static readonly IntPtr NativeMethodInfoPtr_EmitDecrement_Public_Void_Type_0;

		// Token: 0x04000BBB RID: 3003
		private static readonly IntPtr NativeMethodInfoPtr_EmitTypeIs_Public_Void_Type_0;

		// Token: 0x04000BBC RID: 3004
		private static readonly IntPtr NativeMethodInfoPtr_EmitTypeAs_Public_Void_Type_0;

		// Token: 0x04000BBD RID: 3005
		private static readonly IntPtr NativeMethodInfoPtr_EmitLoadField_Public_Void_FieldInfo_0;

		// Token: 0x04000BBE RID: 3006
		private static readonly IntPtr NativeMethodInfoPtr_GetLoadField_Private_Instruction_FieldInfo_0;

		// Token: 0x04000BBF RID: 3007
		private static readonly IntPtr NativeMethodInfoPtr_EmitStoreField_Public_Void_FieldInfo_0;

		// Token: 0x04000BC0 RID: 3008
		private static readonly IntPtr NativeMethodInfoPtr_EmitCall_Public_Void_MethodInfo_0;

		// Token: 0x04000BC1 RID: 3009
		private static readonly IntPtr NativeMethodInfoPtr_EmitCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000BC2 RID: 3010
		private static readonly IntPtr NativeMethodInfoPtr_EmitByRefCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_Il2CppReferenceArray_1_ByRefUpdater_0;

		// Token: 0x04000BC3 RID: 3011
		private static readonly IntPtr NativeMethodInfoPtr_EmitNullableCall_Public_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000BC4 RID: 3012
		private static readonly IntPtr NativeMethodInfoPtr_BuildRuntimeLabels_Private_Il2CppStructArray_1_RuntimeLabel_0;

		// Token: 0x04000BC5 RID: 3013
		private static readonly IntPtr NativeMethodInfoPtr_MakeLabel_Public_BranchLabel_0;

		// Token: 0x04000BC6 RID: 3014
		private static readonly IntPtr NativeMethodInfoPtr_FixupBranch_Internal_Void_Int32_Int32_0;

		// Token: 0x04000BC7 RID: 3015
		private static readonly IntPtr NativeMethodInfoPtr_EnsureLabelIndex_Private_Int32_BranchLabel_0;

		// Token: 0x04000BC8 RID: 3016
		private static readonly IntPtr NativeMethodInfoPtr_MarkRuntimeLabel_Public_Int32_0;

		// Token: 0x04000BC9 RID: 3017
		private static readonly IntPtr NativeMethodInfoPtr_MarkLabel_Public_Void_BranchLabel_0;

		// Token: 0x04000BCA RID: 3018
		private static readonly IntPtr NativeMethodInfoPtr_EmitGoto_Public_Void_BranchLabel_Boolean_Boolean_Boolean_0;

		// Token: 0x04000BCB RID: 3019
		private static readonly IntPtr NativeMethodInfoPtr_EmitBranch_Private_Void_OffsetInstruction_BranchLabel_0;

		// Token: 0x04000BCC RID: 3020
		private static readonly IntPtr NativeMethodInfoPtr_EmitBranch_Public_Void_BranchLabel_0;

		// Token: 0x04000BCD RID: 3021
		private static readonly IntPtr NativeMethodInfoPtr_EmitBranch_Public_Void_BranchLabel_Boolean_Boolean_0;

		// Token: 0x04000BCE RID: 3022
		private static readonly IntPtr NativeMethodInfoPtr_EmitCoalescingBranch_Public_Void_BranchLabel_0;

		// Token: 0x04000BCF RID: 3023
		private static readonly IntPtr NativeMethodInfoPtr_EmitBranchTrue_Public_Void_BranchLabel_0;

		// Token: 0x04000BD0 RID: 3024
		private static readonly IntPtr NativeMethodInfoPtr_EmitBranchFalse_Public_Void_BranchLabel_0;

		// Token: 0x04000BD1 RID: 3025
		private static readonly IntPtr NativeMethodInfoPtr_EmitThrow_Public_Void_0;

		// Token: 0x04000BD2 RID: 3026
		private static readonly IntPtr NativeMethodInfoPtr_EmitThrowVoid_Public_Void_0;

		// Token: 0x04000BD3 RID: 3027
		private static readonly IntPtr NativeMethodInfoPtr_EmitRethrow_Public_Void_0;

		// Token: 0x04000BD4 RID: 3028
		private static readonly IntPtr NativeMethodInfoPtr_EmitRethrowVoid_Public_Void_0;

		// Token: 0x04000BD5 RID: 3029
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterTryFinally_Public_Void_BranchLabel_0;

		// Token: 0x04000BD6 RID: 3030
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterTryCatch_Public_Void_0;

		// Token: 0x04000BD7 RID: 3031
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterTryFault_Public_EnterTryFaultInstruction_BranchLabel_0;

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterFinally_Public_Void_BranchLabel_0;

		// Token: 0x04000BD9 RID: 3033
		private static readonly IntPtr NativeMethodInfoPtr_EmitLeaveFinally_Public_Void_0;

		// Token: 0x04000BDA RID: 3034
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterFault_Public_Void_BranchLabel_0;

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeMethodInfoPtr_EmitLeaveFault_Public_Void_0;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterExceptionFilter_Public_Void_0;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeMethodInfoPtr_EmitLeaveExceptionFilter_Public_Void_0;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterExceptionHandlerNonVoid_Public_Void_0;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeMethodInfoPtr_EmitEnterExceptionHandlerVoid_Public_Void_0;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeMethodInfoPtr_EmitLeaveExceptionHandler_Public_Void_Boolean_BranchLabel_0;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeMethodInfoPtr_EmitIntSwitch_Public_Void_Dictionary_2_T_Int32_0;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeMethodInfoPtr_EmitStringSwitch_Public_Void_Dictionary_2_String_Int32_StrongBox_1_Int32_0;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001D0 RID: 464
		public sealed class DebugView : Object
		{
			// Token: 0x060010FF RID: 4351 RVA: 0x00060EE4 File Offset: 0x0005F0E4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 862595, RefRangeEnd = 862596, XrefRangeStart = 862549, XrefRangeEnd = 862595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Il2CppReferenceArray<InstructionList.DebugView.InstructionView> GetInstructionViews(IReadOnlyList<Instruction> instructions, IReadOnlyList<Object> objects, Func<int, int> labelIndexer, IReadOnlyList<KeyValuePair<int, Object>> debugCookies)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(instructions);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objects);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(labelIndexer);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(debugCookies);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.DebugView.NativeMethodInfoPtr_GetInstructionViews_Internal_Static_Il2CppReferenceArray_1_InstructionView_IReadOnlyList_1_Instruction_IReadOnlyList_1_Object_Func_2_Int32_Int32_IReadOnlyList_1_KeyValuePair_2_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InstructionList.DebugView.InstructionView>>(intPtr3) : null;
			}

			// Token: 0x06001100 RID: 4352 RVA: 0x00060F8A File Offset: 0x0005F18A
			// Note: this type is marked as 'beforefieldinit'.
			static DebugView()
			{
				Il2CppClassPointerStore<InstructionList.DebugView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InstructionList>.NativeClassPtr, "DebugView");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstructionList.DebugView>.NativeClassPtr);
				InstructionList.DebugView.NativeMethodInfoPtr_GetInstructionViews_Internal_Static_Il2CppReferenceArray_1_InstructionView_IReadOnlyList_1_Instruction_IReadOnlyList_1_Object_Func_2_Int32_Int32_IReadOnlyList_1_KeyValuePair_2_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList.DebugView>.NativeClassPtr, 100665478);
			}

			// Token: 0x06001101 RID: 4353 RVA: 0x00002075 File Offset: 0x00000275
			public DebugView(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000BE4 RID: 3044
			private static readonly IntPtr NativeMethodInfoPtr_GetInstructionViews_Internal_Static_Il2CppReferenceArray_1_InstructionView_IReadOnlyList_1_Instruction_IReadOnlyList_1_Object_Func_2_Int32_Int32_IReadOnlyList_1_KeyValuePair_2_Int32_Object_0;

			// Token: 0x020001D1 RID: 465
			public sealed class InstructionView : ValueType
			{
				// Token: 0x06001102 RID: 4354 RVA: 0x00060FC0 File Offset: 0x0005F1C0
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe string GetValue()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.DebugView.InstructionView.NativeMethodInfoPtr_GetValue_Internal_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}

				// Token: 0x06001103 RID: 4355 RVA: 0x00061010 File Offset: 0x0005F210
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862547, XrefRangeEnd = 862549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe InstructionView(Instruction instruction, string name, int index, int stackDepth, int continuationsDepth)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(instruction);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stackDepth;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationsDepth;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionList.DebugView.InstructionView.NativeMethodInfoPtr__ctor_Public_Void_Instruction_String_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001104 RID: 4356 RVA: 0x000610C8 File Offset: 0x0005F2C8
				// Note: this type is marked as 'beforefieldinit'.
				static InstructionView()
				{
					Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InstructionList.DebugView>.NativeClassPtr, "InstructionView");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr);
					InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr, "_index");
					InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__stackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr, "_stackDepth");
					InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__continuationsDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr, "_continuationsDepth");
					InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr, "_name");
					InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__instruction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr, "_instruction");
					InstructionList.DebugView.InstructionView.NativeMethodInfoPtr_GetValue_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr, 100665479);
					InstructionList.DebugView.InstructionView.NativeMethodInfoPtr__ctor_Public_Void_Instruction_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr, 100665480);
				}

				// Token: 0x06001105 RID: 4357 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
				public InstructionView(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06001106 RID: 4358 RVA: 0x0006117F File Offset: 0x0005F37F
				public InstructionView()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstructionList.DebugView.InstructionView>.NativeClassPtr))
				{
				}

				// Token: 0x1700047E RID: 1150
				// (get) Token: 0x06001107 RID: 4359 RVA: 0x00061194 File Offset: 0x0005F394
				// (set) Token: 0x06001108 RID: 4360 RVA: 0x000611BC File Offset: 0x0005F3BC
				public unsafe int _index
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__index);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__index)) = value;
					}
				}

				// Token: 0x1700047F RID: 1151
				// (get) Token: 0x06001109 RID: 4361 RVA: 0x000611E0 File Offset: 0x0005F3E0
				// (set) Token: 0x0600110A RID: 4362 RVA: 0x00061208 File Offset: 0x0005F408
				public unsafe int _stackDepth
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__stackDepth);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__stackDepth)) = value;
					}
				}

				// Token: 0x17000480 RID: 1152
				// (get) Token: 0x0600110B RID: 4363 RVA: 0x0006122C File Offset: 0x0005F42C
				// (set) Token: 0x0600110C RID: 4364 RVA: 0x00061254 File Offset: 0x0005F454
				public unsafe int _continuationsDepth
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__continuationsDepth);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__continuationsDepth)) = value;
					}
				}

				// Token: 0x17000481 RID: 1153
				// (get) Token: 0x0600110D RID: 4365 RVA: 0x00061278 File Offset: 0x0005F478
				// (set) Token: 0x0600110E RID: 4366 RVA: 0x000612A1 File Offset: 0x0005F4A1
				public unsafe string _name
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__name);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x17000482 RID: 1154
				// (get) Token: 0x0600110F RID: 4367 RVA: 0x000612C8 File Offset: 0x0005F4C8
				// (set) Token: 0x06001110 RID: 4368 RVA: 0x000612FC File Offset: 0x0005F4FC
				public unsafe Instruction _instruction
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__instruction);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionList.DebugView.InstructionView.NativeFieldInfoPtr__instruction), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000BE5 RID: 3045
				private static readonly IntPtr NativeFieldInfoPtr__index;

				// Token: 0x04000BE6 RID: 3046
				private static readonly IntPtr NativeFieldInfoPtr__stackDepth;

				// Token: 0x04000BE7 RID: 3047
				private static readonly IntPtr NativeFieldInfoPtr__continuationsDepth;

				// Token: 0x04000BE8 RID: 3048
				private static readonly IntPtr NativeFieldInfoPtr__name;

				// Token: 0x04000BE9 RID: 3049
				private static readonly IntPtr NativeFieldInfoPtr__instruction;

				// Token: 0x04000BEA RID: 3050
				private static readonly IntPtr NativeMethodInfoPtr_GetValue_Internal_String_0;

				// Token: 0x04000BEB RID: 3051
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Instruction_String_Int32_Int32_Int32_0;
			}
		}

		// Token: 0x020001D2 RID: 466
		private sealed class MethodInfoStoreGeneric_EmitIntSwitch_Public_Void_Dictionary_2_T_Int32_0<T>
		{
			// Token: 0x04000BEC RID: 3052
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InstructionList.NativeMethodInfoPtr_EmitIntSwitch_Public_Void_Dictionary_2_T_Int32_0, Il2CppClassPointerStore<InstructionList>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
