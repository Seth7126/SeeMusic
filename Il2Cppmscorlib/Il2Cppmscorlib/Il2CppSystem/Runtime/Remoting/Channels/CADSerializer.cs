using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x02000462 RID: 1122
	public class CADSerializer : Object
	{
		// Token: 0x060036B0 RID: 14000 RVA: 0x00130D3C File Offset: 0x0012EF3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323693, RefRangeEnd = 1323694, XrefRangeStart = 1323687, XrefRangeEnd = 1323693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessage DeserializeMessage(MemoryStream mem, IMethodCallMessage msg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(msg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADSerializer.NativeMethodInfoPtr_DeserializeMessage_Internal_Static_IMessage_MemoryStream_IMethodCallMessage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x00130DB4 File Offset: 0x0012EFB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1323708, RefRangeEnd = 1323711, XrefRangeStart = 1323694, XrefRangeEnd = 1323708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemoryStream SerializeMessage(IMessage msg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADSerializer.NativeMethodInfoPtr_SerializeMessage_Internal_Static_MemoryStream_IMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr3) : null;
			}
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x00130E14 File Offset: 0x0012F014
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323726, RefRangeEnd = 1323727, XrefRangeStart = 1323711, XrefRangeEnd = 1323726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object DeserializeObjectSafe(Il2CppStructArray<byte> mem)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADSerializer.NativeMethodInfoPtr_DeserializeObjectSafe_Internal_Static_Object_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x00130E74 File Offset: 0x0012F074
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1323741, RefRangeEnd = 1323746, XrefRangeStart = 1323727, XrefRangeEnd = 1323741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemoryStream SerializeObject(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADSerializer.NativeMethodInfoPtr_SerializeObject_Internal_Static_MemoryStream_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr3) : null;
			}
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x00130ED4 File Offset: 0x0012F0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323746, XrefRangeEnd = 1323753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object DeserializeObject(MemoryStream mem)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADSerializer.NativeMethodInfoPtr_DeserializeObject_Internal_Static_Object_MemoryStream_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x00130F34 File Offset: 0x0012F134
		// Note: this type is marked as 'beforefieldinit'.
		static CADSerializer()
		{
			Il2CppClassPointerStore<CADSerializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "CADSerializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CADSerializer>.NativeClassPtr);
			CADSerializer.NativeMethodInfoPtr_DeserializeMessage_Internal_Static_IMessage_MemoryStream_IMethodCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADSerializer>.NativeClassPtr, 100670954);
			CADSerializer.NativeMethodInfoPtr_SerializeMessage_Internal_Static_MemoryStream_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADSerializer>.NativeClassPtr, 100670955);
			CADSerializer.NativeMethodInfoPtr_DeserializeObjectSafe_Internal_Static_Object_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADSerializer>.NativeClassPtr, 100670956);
			CADSerializer.NativeMethodInfoPtr_SerializeObject_Internal_Static_MemoryStream_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADSerializer>.NativeClassPtr, 100670957);
			CADSerializer.NativeMethodInfoPtr_DeserializeObject_Internal_Static_Object_MemoryStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADSerializer>.NativeClassPtr, 100670958);
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x0000215C File Offset: 0x0000035C
		public CADSerializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F59 RID: 12121
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeMessage_Internal_Static_IMessage_MemoryStream_IMethodCallMessage_0;

		// Token: 0x04002F5A RID: 12122
		private static readonly IntPtr NativeMethodInfoPtr_SerializeMessage_Internal_Static_MemoryStream_IMessage_0;

		// Token: 0x04002F5B RID: 12123
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObjectSafe_Internal_Static_Object_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002F5C RID: 12124
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Internal_Static_MemoryStream_Object_0;

		// Token: 0x04002F5D RID: 12125
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObject_Internal_Static_Object_MemoryStream_0;
	}
}
