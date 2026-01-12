using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001D3 RID: 467
	public sealed class InterpretedFrame : Object
	{
		// Token: 0x06001112 RID: 4370 RVA: 0x00061378 File Offset: 0x0005F578
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 863833, RefRangeEnd = 863834, XrefRangeStart = 863816, XrefRangeEnd = 863833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InterpretedFrame(Interpreter interpreter, Il2CppReferenceArray<IStrongBox> closure)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(interpreter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(closure);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr__ctor_Internal_Void_Interpreter_Il2CppReferenceArray_1_IStrongBox_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x000613F4 File Offset: 0x0005F5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863834, XrefRangeEnd = 863848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugInfo GetDebugInfo(int instructionIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instructionIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_GetDebugInfo_Public_DebugInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0006145C File Offset: 0x0005F65C
		public unsafe string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x000614A8 File Offset: 0x0005F6A8
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 863854, RefRangeEnd = 863910, XrefRangeStart = 863848, XrefRangeEnd = 863854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x00061504 File Offset: 0x0005F704
		[CallerCount(104)]
		[CachedScanResults(RefRangeStart = 863923, RefRangeEnd = 864027, XrefRangeStart = 863910, XrefRangeEnd = 863923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x00061558 File Offset: 0x0005F758
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 864034, RefRangeEnd = 864046, XrefRangeStart = 864027, XrefRangeEnd = 864034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x000615AC File Offset: 0x0005F7AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 864051, RefRangeEnd = 864057, XrefRangeStart = 864046, XrefRangeEnd = 864051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(byte value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x00061600 File Offset: 0x0005F800
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 864062, RefRangeEnd = 864068, XrefRangeStart = 864057, XrefRangeEnd = 864062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(sbyte value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00061654 File Offset: 0x0005F854
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 864073, RefRangeEnd = 864083, XrefRangeStart = 864068, XrefRangeEnd = 864073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(short value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x000616A8 File Offset: 0x0005F8A8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 864088, RefRangeEnd = 864096, XrefRangeStart = 864083, XrefRangeEnd = 864088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(ushort value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000616FC File Offset: 0x0005F8FC
		[CallerCount(178)]
		[CachedScanResults(RefRangeStart = 864096, RefRangeEnd = 864274, XrefRangeStart = 864096, XrefRangeEnd = 864096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Pop_Public_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00061754 File Offset: 0x0005F954
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 864274, RefRangeEnd = 864276, XrefRangeStart = 864274, XrefRangeEnd = 864274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStackDepth(int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_SetStackDepth_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x000617A8 File Offset: 0x0005F9A8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 864276, RefRangeEnd = 864283, XrefRangeStart = 864276, XrefRangeEnd = 864276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Peek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Peek_Public_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00061800 File Offset: 0x0005FA00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 864285, RefRangeEnd = 864286, XrefRangeStart = 864283, XrefRangeEnd = 864285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Dup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x00061844 File Offset: 0x0005FA44
		public unsafe InterpretedFrame Parent
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_get_Parent_Public_get_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InterpretedFrame>(intPtr3) : null;
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0006189C File Offset: 0x0005FA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864286, XrefRangeEnd = 864292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<InterpretedFrameInfo> GetStackTraceDebugInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_GetStackTraceDebugInfo_Public_IEnumerable_1_InterpretedFrameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<InterpretedFrameInfo>>(intPtr3) : null;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x000618F4 File Offset: 0x0005FAF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 864322, RefRangeEnd = 864323, XrefRangeStart = 864292, XrefRangeEnd = 864322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTraceToException(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_SaveTraceToException_Internal_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00061950 File Offset: 0x0005FB50
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 864332, RefRangeEnd = 864367, XrefRangeStart = 864323, XrefRangeEnd = 864332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InterpretedFrame Enter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Enter_Internal_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InterpretedFrame>(intPtr3) : null;
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x000619A8 File Offset: 0x0005FBA8
		[CallerCount(64)]
		[CachedScanResults(RefRangeStart = 864373, RefRangeEnd = 864437, XrefRangeStart = 864367, XrefRangeEnd = 864373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Leave(InterpretedFrame prevFrame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prevFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Leave_Internal_Void_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00061A04 File Offset: 0x0005FC04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 864437, RefRangeEnd = 864439, XrefRangeStart = 864437, XrefRangeEnd = 864437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsJumpHappened()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_IsJumpHappened_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x00061A54 File Offset: 0x0005FC54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 630372, RefRangeEnd = 630375, XrefRangeStart = 630372, XrefRangeEnd = 630375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveContinuation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_RemoveContinuation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x00061A98 File Offset: 0x0005FC98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 864439, RefRangeEnd = 864441, XrefRangeStart = 864439, XrefRangeEnd = 864439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushContinuation(int continuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref continuation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_PushContinuation_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x00061AEC File Offset: 0x0005FCEC
		[CallerCount(0)]
		public unsafe int YieldToCurrentContinuation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_YieldToCurrentContinuation_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00061B3C File Offset: 0x0005FD3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 864451, RefRangeEnd = 864452, XrefRangeStart = 864441, XrefRangeEnd = 864451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int YieldToPendingContinuation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_YieldToPendingContinuation_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x00061B8C File Offset: 0x0005FD8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 864464, RefRangeEnd = 864466, XrefRangeStart = 864452, XrefRangeEnd = 864464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushPendingContinuation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_PushPendingContinuation_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00061BD0 File Offset: 0x0005FDD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 864470, RefRangeEnd = 864472, XrefRangeStart = 864466, XrefRangeEnd = 864470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopPendingContinuation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_PopPendingContinuation_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x00061C14 File Offset: 0x0005FE14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 864474, RefRangeEnd = 864476, XrefRangeStart = 864472, XrefRangeEnd = 864474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Goto(int labelIndex, Object value, bool gotoExceptionHandler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gotoExceptionHandler;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame.NativeMethodInfoPtr_Goto_Public_Int32_Int32_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x00061CA4 File Offset: 0x0005FEA4
		// Note: this type is marked as 'beforefieldinit'.
		static InterpretedFrame()
		{
			Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "InterpretedFrame");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr);
			InterpretedFrame.NativeFieldInfoPtr_s_currentFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "s_currentFrame");
			InterpretedFrame.NativeFieldInfoPtr_Interpreter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "Interpreter");
			InterpretedFrame.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "_parent");
			InterpretedFrame.NativeFieldInfoPtr__continuations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "_continuations");
			InterpretedFrame.NativeFieldInfoPtr__continuationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "_continuationIndex");
			InterpretedFrame.NativeFieldInfoPtr__pendingContinuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "_pendingContinuation");
			InterpretedFrame.NativeFieldInfoPtr__pendingValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "_pendingValue");
			InterpretedFrame.NativeFieldInfoPtr_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "Data");
			InterpretedFrame.NativeFieldInfoPtr_Closure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "Closure");
			InterpretedFrame.NativeFieldInfoPtr_StackIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "StackIndex");
			InterpretedFrame.NativeFieldInfoPtr_InstructionIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "InstructionIndex");
			InterpretedFrame.NativeMethodInfoPtr__ctor_Internal_Void_Interpreter_Il2CppReferenceArray_1_IStrongBox_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665481);
			InterpretedFrame.NativeMethodInfoPtr_GetDebugInfo_Public_DebugInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665482);
			InterpretedFrame.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665483);
			InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665484);
			InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665485);
			InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665486);
			InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665487);
			InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665488);
			InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665489);
			InterpretedFrame.NativeMethodInfoPtr_Push_Public_Void_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665490);
			InterpretedFrame.NativeMethodInfoPtr_Pop_Public_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665491);
			InterpretedFrame.NativeMethodInfoPtr_SetStackDepth_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665492);
			InterpretedFrame.NativeMethodInfoPtr_Peek_Public_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665493);
			InterpretedFrame.NativeMethodInfoPtr_Dup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665494);
			InterpretedFrame.NativeMethodInfoPtr_get_Parent_Public_get_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665495);
			InterpretedFrame.NativeMethodInfoPtr_GetStackTraceDebugInfo_Public_IEnumerable_1_InterpretedFrameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665496);
			InterpretedFrame.NativeMethodInfoPtr_SaveTraceToException_Internal_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665497);
			InterpretedFrame.NativeMethodInfoPtr_Enter_Internal_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665498);
			InterpretedFrame.NativeMethodInfoPtr_Leave_Internal_Void_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665499);
			InterpretedFrame.NativeMethodInfoPtr_IsJumpHappened_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665500);
			InterpretedFrame.NativeMethodInfoPtr_RemoveContinuation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665501);
			InterpretedFrame.NativeMethodInfoPtr_PushContinuation_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665502);
			InterpretedFrame.NativeMethodInfoPtr_YieldToCurrentContinuation_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665503);
			InterpretedFrame.NativeMethodInfoPtr_YieldToPendingContinuation_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665504);
			InterpretedFrame.NativeMethodInfoPtr_PushPendingContinuation_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665505);
			InterpretedFrame.NativeMethodInfoPtr_PopPendingContinuation_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665506);
			InterpretedFrame.NativeMethodInfoPtr_Goto_Public_Int32_Int32_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, 100665507);
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00002075 File Offset: 0x00000275
		public InterpretedFrame(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x00061FCC File Offset: 0x000601CC
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x00061FF7 File Offset: 0x000601F7
		public unsafe static InterpretedFrame s_currentFrame
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InterpretedFrame.NativeFieldInfoPtr_s_currentFrame, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InterpretedFrame>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InterpretedFrame.NativeFieldInfoPtr_s_currentFrame, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0006200C File Offset: 0x0006020C
		// (set) Token: 0x06001132 RID: 4402 RVA: 0x00062040 File Offset: 0x00060240
		public unsafe Interpreter Interpreter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_Interpreter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Interpreter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_Interpreter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x00062068 File Offset: 0x00060268
		// (set) Token: 0x06001134 RID: 4404 RVA: 0x0006209C File Offset: 0x0006029C
		public unsafe InterpretedFrame _parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InterpretedFrame>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x000620C4 File Offset: 0x000602C4
		// (set) Token: 0x06001136 RID: 4406 RVA: 0x000620F8 File Offset: 0x000602F8
		public unsafe Il2CppStructArray<int> _continuations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__continuations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__continuations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x00062120 File Offset: 0x00060320
		// (set) Token: 0x06001138 RID: 4408 RVA: 0x00062148 File Offset: 0x00060348
		public unsafe int _continuationIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__continuationIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__continuationIndex)) = value;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x0006216C File Offset: 0x0006036C
		// (set) Token: 0x0600113A RID: 4410 RVA: 0x00062194 File Offset: 0x00060394
		public unsafe int _pendingContinuation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__pendingContinuation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__pendingContinuation)) = value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x000621B8 File Offset: 0x000603B8
		// (set) Token: 0x0600113C RID: 4412 RVA: 0x000621EC File Offset: 0x000603EC
		public unsafe Object _pendingValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__pendingValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr__pendingValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x00062214 File Offset: 0x00060414
		// (set) Token: 0x0600113E RID: 4414 RVA: 0x00062248 File Offset: 0x00060448
		public unsafe Il2CppReferenceArray<Object> Data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_Data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_Data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x00062270 File Offset: 0x00060470
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x000622A4 File Offset: 0x000604A4
		public unsafe Il2CppReferenceArray<IStrongBox> Closure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_Closure);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IStrongBox>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_Closure), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x000622CC File Offset: 0x000604CC
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x000622F4 File Offset: 0x000604F4
		public unsafe int StackIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_StackIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_StackIndex)) = value;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x00062318 File Offset: 0x00060518
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x00062340 File Offset: 0x00060540
		public unsafe int InstructionIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_InstructionIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame.NativeFieldInfoPtr_InstructionIndex)) = value;
			}
		}

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeFieldInfoPtr_s_currentFrame;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeFieldInfoPtr_Interpreter;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeFieldInfoPtr__parent;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeFieldInfoPtr__continuations;

		// Token: 0x04000BF1 RID: 3057
		private static readonly IntPtr NativeFieldInfoPtr__continuationIndex;

		// Token: 0x04000BF2 RID: 3058
		private static readonly IntPtr NativeFieldInfoPtr__pendingContinuation;

		// Token: 0x04000BF3 RID: 3059
		private static readonly IntPtr NativeFieldInfoPtr__pendingValue;

		// Token: 0x04000BF4 RID: 3060
		private static readonly IntPtr NativeFieldInfoPtr_Data;

		// Token: 0x04000BF5 RID: 3061
		private static readonly IntPtr NativeFieldInfoPtr_Closure;

		// Token: 0x04000BF6 RID: 3062
		private static readonly IntPtr NativeFieldInfoPtr_StackIndex;

		// Token: 0x04000BF7 RID: 3063
		private static readonly IntPtr NativeFieldInfoPtr_InstructionIndex;

		// Token: 0x04000BF8 RID: 3064
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Interpreter_Il2CppReferenceArray_1_IStrongBox_0;

		// Token: 0x04000BF9 RID: 3065
		private static readonly IntPtr NativeMethodInfoPtr_GetDebugInfo_Public_DebugInfo_Int32_0;

		// Token: 0x04000BFA RID: 3066
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000BFB RID: 3067
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Object_0;

		// Token: 0x04000BFC RID: 3068
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Boolean_0;

		// Token: 0x04000BFD RID: 3069
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Int32_0;

		// Token: 0x04000BFE RID: 3070
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Byte_0;

		// Token: 0x04000BFF RID: 3071
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_SByte_0;

		// Token: 0x04000C00 RID: 3072
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Int16_0;

		// Token: 0x04000C01 RID: 3073
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_UInt16_0;

		// Token: 0x04000C02 RID: 3074
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Public_Object_0;

		// Token: 0x04000C03 RID: 3075
		private static readonly IntPtr NativeMethodInfoPtr_SetStackDepth_Internal_Void_Int32_0;

		// Token: 0x04000C04 RID: 3076
		private static readonly IntPtr NativeMethodInfoPtr_Peek_Public_Object_0;

		// Token: 0x04000C05 RID: 3077
		private static readonly IntPtr NativeMethodInfoPtr_Dup_Public_Void_0;

		// Token: 0x04000C06 RID: 3078
		private static readonly IntPtr NativeMethodInfoPtr_get_Parent_Public_get_InterpretedFrame_0;

		// Token: 0x04000C07 RID: 3079
		private static readonly IntPtr NativeMethodInfoPtr_GetStackTraceDebugInfo_Public_IEnumerable_1_InterpretedFrameInfo_0;

		// Token: 0x04000C08 RID: 3080
		private static readonly IntPtr NativeMethodInfoPtr_SaveTraceToException_Internal_Void_Exception_0;

		// Token: 0x04000C09 RID: 3081
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Internal_InterpretedFrame_0;

		// Token: 0x04000C0A RID: 3082
		private static readonly IntPtr NativeMethodInfoPtr_Leave_Internal_Void_InterpretedFrame_0;

		// Token: 0x04000C0B RID: 3083
		private static readonly IntPtr NativeMethodInfoPtr_IsJumpHappened_Internal_Boolean_0;

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeMethodInfoPtr_RemoveContinuation_Public_Void_0;

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeMethodInfoPtr_PushContinuation_Public_Void_Int32_0;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeMethodInfoPtr_YieldToCurrentContinuation_Public_Int32_0;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeMethodInfoPtr_YieldToPendingContinuation_Public_Int32_0;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeMethodInfoPtr_PushPendingContinuation_Internal_Void_0;

		// Token: 0x04000C11 RID: 3089
		private static readonly IntPtr NativeMethodInfoPtr_PopPendingContinuation_Internal_Void_0;

		// Token: 0x04000C12 RID: 3090
		private static readonly IntPtr NativeMethodInfoPtr_Goto_Public_Int32_Int32_Object_Boolean_0;

		// Token: 0x020001D4 RID: 468
		[ObfuscatedName("System.Linq.Expressions.Interpreter.InterpretedFrame/<GetStackTraceDebugInfo>d__29")]
		public sealed class _GetStackTraceDebugInfo_d__29 : Object
		{
			// Token: 0x06001145 RID: 4421 RVA: 0x00062364 File Offset: 0x00060564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetStackTraceDebugInfo_d__29(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001146 RID: 4422 RVA: 0x000623C4 File Offset: 0x000605C4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001147 RID: 4423 RVA: 0x00062408 File Offset: 0x00060608
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863784, XrefRangeEnd = 863805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000495 RID: 1173
			// (get) Token: 0x06001148 RID: 4424 RVA: 0x00062458 File Offset: 0x00060658
			public unsafe InterpretedFrameInfo System.Collections.Generic.IEnumerator<System.Linq.Expressions.Interpreter.InterpretedFrameInfo>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_Expressions_Interpreter_InterpretedFrameInfo__get_Current_Private_Virtual_Final_New_get_InterpretedFrameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new InterpretedFrameInfo(intPtr);
				}
			}

			// Token: 0x06001149 RID: 4425 RVA: 0x000624A4 File Offset: 0x000606A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863805, XrefRangeEnd = 863811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000496 RID: 1174
			// (get) Token: 0x0600114A RID: 4426 RVA: 0x000624E8 File Offset: 0x000606E8
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863811, XrefRangeEnd = 863814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600114B RID: 4427 RVA: 0x00062540 File Offset: 0x00060740
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 863814, XrefRangeEnd = 863816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<InterpretedFrameInfo> System_Collections_Generic_IEnumerable_System_Linq_Expressions_Interpreter_InterpretedFrameInfo__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Linq_Expressions_Interpreter_InterpretedFrameInfo__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_InterpretedFrameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<InterpretedFrameInfo>>(intPtr3) : null;
			}

			// Token: 0x0600114C RID: 4428 RVA: 0x00062598 File Offset: 0x00060798
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600114D RID: 4429 RVA: 0x000625F0 File Offset: 0x000607F0
			// Note: this type is marked as 'beforefieldinit'.
			static _GetStackTraceDebugInfo_d__29()
			{
				Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InterpretedFrame>.NativeClassPtr, "<GetStackTraceDebugInfo>d__29");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, "<>1__state");
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_InterpretedFrameInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, "<>2__current");
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, "<>l__initialThreadId");
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Public_InterpretedFrame_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, "<>4__this");
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr__frame_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, "<frame>5__2");
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665508);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665509);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665510);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_Expressions_Interpreter_InterpretedFrameInfo__get_Current_Private_Virtual_Final_New_get_InterpretedFrameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665511);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665512);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665513);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Linq_Expressions_Interpreter_InterpretedFrameInfo__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_InterpretedFrameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665514);
				InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrame._GetStackTraceDebugInfo_d__29>.NativeClassPtr, 100665515);
			}

			// Token: 0x0600114E RID: 4430 RVA: 0x00002075 File Offset: 0x00000275
			public _GetStackTraceDebugInfo_d__29(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000490 RID: 1168
			// (get) Token: 0x0600114F RID: 4431 RVA: 0x00062720 File Offset: 0x00060920
			// (set) Token: 0x06001150 RID: 4432 RVA: 0x00062748 File Offset: 0x00060948
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000491 RID: 1169
			// (get) Token: 0x06001151 RID: 4433 RVA: 0x0006276C File Offset: 0x0006096C
			// (set) Token: 0x06001152 RID: 4434 RVA: 0x0006279E File Offset: 0x0006099E
			public InterpretedFrameInfo field_Private_InterpretedFrameInfo_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_InterpretedFrameInfo_0);
					return new InterpretedFrameInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_InterpretedFrameInfo_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000492 RID: 1170
			// (get) Token: 0x06001153 RID: 4435 RVA: 0x000627D4 File Offset: 0x000609D4
			// (set) Token: 0x06001154 RID: 4436 RVA: 0x000627FC File Offset: 0x000609FC
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000493 RID: 1171
			// (get) Token: 0x06001155 RID: 4437 RVA: 0x00062820 File Offset: 0x00060A20
			// (set) Token: 0x06001156 RID: 4438 RVA: 0x00062854 File Offset: 0x00060A54
			public unsafe InterpretedFrame field_Public_InterpretedFrame_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Public_InterpretedFrame_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InterpretedFrame>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr_field_Public_InterpretedFrame_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000494 RID: 1172
			// (get) Token: 0x06001157 RID: 4439 RVA: 0x0006287C File Offset: 0x00060A7C
			// (set) Token: 0x06001158 RID: 4440 RVA: 0x000628B0 File Offset: 0x00060AB0
			public unsafe InterpretedFrame _frame_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr__frame_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InterpretedFrame>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrame._GetStackTraceDebugInfo_d__29.NativeFieldInfoPtr__frame_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C13 RID: 3091
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000C14 RID: 3092
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_InterpretedFrameInfo_0;

			// Token: 0x04000C15 RID: 3093
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000C16 RID: 3094
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_InterpretedFrame_0;

			// Token: 0x04000C17 RID: 3095
			private static readonly IntPtr NativeFieldInfoPtr__frame_5__2;

			// Token: 0x04000C18 RID: 3096
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000C19 RID: 3097
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000C1A RID: 3098
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000C1B RID: 3099
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_Expressions_Interpreter_InterpretedFrameInfo__get_Current_Private_Virtual_Final_New_get_InterpretedFrameInfo_0;

			// Token: 0x04000C1C RID: 3100
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000C1D RID: 3101
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000C1E RID: 3102
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Linq_Expressions_Interpreter_InterpretedFrameInfo__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_InterpretedFrameInfo_0;

			// Token: 0x04000C1F RID: 3103
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
