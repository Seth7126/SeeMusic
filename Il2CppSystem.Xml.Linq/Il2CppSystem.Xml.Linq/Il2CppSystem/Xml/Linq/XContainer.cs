using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000009 RID: 9
	public class XContainer : XNode
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00003038 File Offset: 0x00001238
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XContainer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XContainer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003084 File Offset: 0x00001284
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1153824, RefRangeEnd = 1153827, XrefRangeStart = 1153818, XrefRangeEnd = 1153824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XContainer(XContainer other)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XContainer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr__ctor_Internal_Void_XContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000030E8 File Offset: 0x000012E8
		public unsafe XNode LastNode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1153842, RefRangeEnd = 1153844, XrefRangeStart = 1153827, XrefRangeEnd = 1153842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_get_LastNode_Public_get_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003140 File Offset: 0x00001340
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1153862, RefRangeEnd = 1153864, XrefRangeStart = 1153844, XrefRangeEnd = 1153862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Object content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_Add_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000319C File Offset: 0x0000139C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1153868, RefRangeEnd = 1153871, XrefRangeStart = 1153864, XrefRangeEnd = 1153868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XElement Element(XName name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_Element_Public_XElement_XName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr3) : null;
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000320C File Offset: 0x0000140C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1153878, RefRangeEnd = 1153880, XrefRangeStart = 1153871, XrefRangeEnd = 1153878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<XElement> Elements(XName name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_Elements_Public_IEnumerable_1_XElement_XName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<XElement>>(intPtr3) : null;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000327C File Offset: 0x0000147C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1153886, RefRangeEnd = 1153891, XrefRangeStart = 1153880, XrefRangeEnd = 1153886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<XNode> Nodes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_Nodes_Public_IEnumerable_1_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<XNode>>(intPtr3) : null;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000032D4 File Offset: 0x000014D4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddAttribute(XAttribute a)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainer.NativeMethodInfoPtr_AddAttribute_Internal_Virtual_New_Void_XAttribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003338 File Offset: 0x00001538
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddAttributeSkipNotify(XAttribute a)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainer.NativeMethodInfoPtr_AddAttributeSkipNotify_Internal_Virtual_New_Void_XAttribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000339C File Offset: 0x0000159C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1153976, RefRangeEnd = 1153979, XrefRangeStart = 1153891, XrefRangeEnd = 1153976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddContentSkipNotify(Object content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_AddContentSkipNotify_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000033F8 File Offset: 0x000015F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153979, XrefRangeEnd = 1153983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNode(XNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_AddNode_Internal_Void_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003454 File Offset: 0x00001654
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1153987, RefRangeEnd = 1153990, XrefRangeStart = 1153983, XrefRangeEnd = 1153987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNodeSkipNotify(XNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_AddNodeSkipNotify_Internal_Void_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000034B0 File Offset: 0x000016B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153990, XrefRangeEnd = 1154003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_AddString_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000350C File Offset: 0x0000170C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154003, XrefRangeEnd = 1154018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddStringSkipNotify(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_AddStringSkipNotify_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003568 File Offset: 0x00001768
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1154028, RefRangeEnd = 1154031, XrefRangeStart = 1154018, XrefRangeEnd = 1154028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendNode(XNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_AppendNode_Internal_Void_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000035C4 File Offset: 0x000017C4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1154042, RefRangeEnd = 1154047, XrefRangeStart = 1154031, XrefRangeEnd = 1154042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendNodeSkipNotify(XNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_AppendNodeSkipNotify_Internal_Void_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003620 File Offset: 0x00001820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154047, XrefRangeEnd = 1154051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AppendText(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainer.NativeMethodInfoPtr_AppendText_Internal_Virtual_Void_StringBuilder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003684 File Offset: 0x00001884
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1154062, RefRangeEnd = 1154070, XrefRangeStart = 1154051, XrefRangeEnd = 1154062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConvertTextToNode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_ConvertTextToNode_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000036C8 File Offset: 0x000018C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154070, XrefRangeEnd = 1154077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<XElement> GetElements(XName name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_GetElements_Private_IEnumerable_1_XElement_XName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<XElement>>(intPtr3) : null;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003738 File Offset: 0x00001938
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1154137, RefRangeEnd = 1154142, XrefRangeStart = 1154077, XrefRangeEnd = 1154137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetStringValue(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_GetStringValue_Internal_Static_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000378C File Offset: 0x0000198C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154142, XrefRangeEnd = 1154148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadContentFrom(XmlReader r)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_ReadContentFrom_Internal_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000037E8 File Offset: 0x000019E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1154161, RefRangeEnd = 1154164, XrefRangeStart = 1154148, XrefRangeEnd = 1154161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadContentFrom(XmlReader r, LoadOptions o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref o;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_ReadContentFrom_Internal_Void_XmlReader_LoadOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003854 File Offset: 0x00001A54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1154181, RefRangeEnd = 1154183, XrefRangeStart = 1154164, XrefRangeEnd = 1154181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveNode(XNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_RemoveNode_Internal_Void_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000038B0 File Offset: 0x00001AB0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ValidateNode(XNode node, XNode previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previous);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainer.NativeMethodInfoPtr_ValidateNode_Internal_Virtual_New_Void_XNode_XNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000392C File Offset: 0x00001B2C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ValidateString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainer.NativeMethodInfoPtr_ValidateString_Internal_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003990 File Offset: 0x00001B90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1154188, RefRangeEnd = 1154190, XrefRangeStart = 1154183, XrefRangeEnd = 1154188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteContentTo(XmlWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.NativeMethodInfoPtr_WriteContentTo_Internal_Void_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000039EC File Offset: 0x00001BEC
		// Note: this type is marked as 'beforefieldinit'.
		static XContainer()
		{
			Il2CppClassPointerStore<XContainer>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "XContainer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XContainer>.NativeClassPtr);
			XContainer.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer>.NativeClassPtr, "content");
			XContainer.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663322);
			XContainer.NativeMethodInfoPtr__ctor_Internal_Void_XContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663323);
			XContainer.NativeMethodInfoPtr_get_LastNode_Public_get_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663324);
			XContainer.NativeMethodInfoPtr_Add_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663325);
			XContainer.NativeMethodInfoPtr_Element_Public_XElement_XName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663326);
			XContainer.NativeMethodInfoPtr_Elements_Public_IEnumerable_1_XElement_XName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663327);
			XContainer.NativeMethodInfoPtr_Nodes_Public_IEnumerable_1_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663328);
			XContainer.NativeMethodInfoPtr_AddAttribute_Internal_Virtual_New_Void_XAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663329);
			XContainer.NativeMethodInfoPtr_AddAttributeSkipNotify_Internal_Virtual_New_Void_XAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663330);
			XContainer.NativeMethodInfoPtr_AddContentSkipNotify_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663331);
			XContainer.NativeMethodInfoPtr_AddNode_Internal_Void_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663332);
			XContainer.NativeMethodInfoPtr_AddNodeSkipNotify_Internal_Void_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663333);
			XContainer.NativeMethodInfoPtr_AddString_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663334);
			XContainer.NativeMethodInfoPtr_AddStringSkipNotify_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663335);
			XContainer.NativeMethodInfoPtr_AppendNode_Internal_Void_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663336);
			XContainer.NativeMethodInfoPtr_AppendNodeSkipNotify_Internal_Void_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663337);
			XContainer.NativeMethodInfoPtr_AppendText_Internal_Virtual_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663338);
			XContainer.NativeMethodInfoPtr_ConvertTextToNode_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663339);
			XContainer.NativeMethodInfoPtr_GetElements_Private_IEnumerable_1_XElement_XName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663340);
			XContainer.NativeMethodInfoPtr_GetStringValue_Internal_Static_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663341);
			XContainer.NativeMethodInfoPtr_ReadContentFrom_Internal_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663342);
			XContainer.NativeMethodInfoPtr_ReadContentFrom_Internal_Void_XmlReader_LoadOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663343);
			XContainer.NativeMethodInfoPtr_RemoveNode_Internal_Void_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663344);
			XContainer.NativeMethodInfoPtr_ValidateNode_Internal_Virtual_New_Void_XNode_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663345);
			XContainer.NativeMethodInfoPtr_ValidateString_Internal_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663346);
			XContainer.NativeMethodInfoPtr_WriteContentTo_Internal_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer>.NativeClassPtr, 100663347);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002FDC File Offset: 0x000011DC
		public XContainer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003C38 File Offset: 0x00001E38
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00003C6C File Offset: 0x00001E6C
		public unsafe Object content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.NativeFieldInfoPtr_content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.NativeFieldInfoPtr_content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_content;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XContainer_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_get_LastNode_Public_get_XNode_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_Object_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Element_Public_XElement_XName_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_Elements_Public_IEnumerable_1_XElement_XName_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_Nodes_Public_IEnumerable_1_XNode_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_AddAttribute_Internal_Virtual_New_Void_XAttribute_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_AddAttributeSkipNotify_Internal_Virtual_New_Void_XAttribute_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_AddContentSkipNotify_Internal_Void_Object_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_AddNode_Internal_Void_XNode_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_AddNodeSkipNotify_Internal_Void_XNode_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_AddString_Internal_Void_String_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_AddStringSkipNotify_Internal_Void_String_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_AppendNode_Internal_Void_XNode_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_AppendNodeSkipNotify_Internal_Void_XNode_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_AppendText_Internal_Virtual_Void_StringBuilder_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTextToNode_Internal_Void_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_GetElements_Private_IEnumerable_1_XElement_XName_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_GetStringValue_Internal_Static_String_Object_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_ReadContentFrom_Internal_Void_XmlReader_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_ReadContentFrom_Internal_Void_XmlReader_LoadOptions_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_RemoveNode_Internal_Void_XNode_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_ValidateNode_Internal_Virtual_New_Void_XNode_XNode_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_ValidateString_Internal_Virtual_New_Void_String_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_WriteContentTo_Internal_Void_XmlWriter_0;

		// Token: 0x0200000A RID: 10
		public sealed class ContentReader : Object
		{
			// Token: 0x06000054 RID: 84 RVA: 0x00003C94 File Offset: 0x00001E94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContentReader(XContainer rootContainer)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootContainer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.ContentReader.NativeMethodInfoPtr__ctor_Public_Void_XContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000055 RID: 85 RVA: 0x00003CF8 File Offset: 0x00001EF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153669, XrefRangeEnd = 1153678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContentReader(XContainer rootContainer, XmlReader r, LoadOptions o)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootContainer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(r);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref o;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.ContentReader.NativeMethodInfoPtr__ctor_Public_Void_XContainer_XmlReader_LoadOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000056 RID: 86 RVA: 0x00003D88 File Offset: 0x00001F88
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1153715, RefRangeEnd = 1153716, XrefRangeStart = 1153678, XrefRangeEnd = 1153715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ReadContentFrom(XContainer rootContainer, XmlReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootContainer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.ContentReader.NativeMethodInfoPtr_ReadContentFrom_Public_Boolean_XContainer_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00003E08 File Offset: 0x00002008
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1153772, RefRangeEnd = 1153773, XrefRangeStart = 1153716, XrefRangeEnd = 1153772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ReadContentFrom(XContainer rootContainer, XmlReader r, LoadOptions o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootContainer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(r);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref o;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer.ContentReader.NativeMethodInfoPtr_ReadContentFrom_Public_Boolean_XContainer_XmlReader_LoadOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00003E9C File Offset: 0x0000209C
			// Note: this type is marked as 'beforefieldinit'.
			static ContentReader()
			{
				Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XContainer>.NativeClassPtr, "ContentReader");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr);
				XContainer.ContentReader.NativeFieldInfoPtr__eCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, "_eCache");
				XContainer.ContentReader.NativeFieldInfoPtr__aCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, "_aCache");
				XContainer.ContentReader.NativeFieldInfoPtr__lineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, "_lineInfo");
				XContainer.ContentReader.NativeFieldInfoPtr__currentContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, "_currentContainer");
				XContainer.ContentReader.NativeFieldInfoPtr__baseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, "_baseUri");
				XContainer.ContentReader.NativeMethodInfoPtr__ctor_Public_Void_XContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, 100663348);
				XContainer.ContentReader.NativeMethodInfoPtr__ctor_Public_Void_XContainer_XmlReader_LoadOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, 100663349);
				XContainer.ContentReader.NativeMethodInfoPtr_ReadContentFrom_Public_Boolean_XContainer_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, 100663350);
				XContainer.ContentReader.NativeMethodInfoPtr_ReadContentFrom_Public_Boolean_XContainer_XmlReader_LoadOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer.ContentReader>.NativeClassPtr, 100663351);
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00002198 File Offset: 0x00000398
			public ContentReader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x0600005A RID: 90 RVA: 0x00003F7C File Offset: 0x0000217C
			// (set) Token: 0x0600005B RID: 91 RVA: 0x00003FAE File Offset: 0x000021AE
			public NamespaceCache _eCache
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__eCache);
					return new NamespaceCache(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__eCache), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600005C RID: 92 RVA: 0x00003FE4 File Offset: 0x000021E4
			// (set) Token: 0x0600005D RID: 93 RVA: 0x00004016 File Offset: 0x00002216
			public NamespaceCache _aCache
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__aCache);
					return new NamespaceCache(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__aCache), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600005E RID: 94 RVA: 0x0000404C File Offset: 0x0000224C
			// (set) Token: 0x0600005F RID: 95 RVA: 0x00004080 File Offset: 0x00002280
			public unsafe IXmlLineInfo _lineInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__lineInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IXmlLineInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__lineInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000060 RID: 96 RVA: 0x000040A8 File Offset: 0x000022A8
			// (set) Token: 0x06000061 RID: 97 RVA: 0x000040DC File Offset: 0x000022DC
			public unsafe XContainer _currentContainer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__currentContainer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XContainer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__currentContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000062 RID: 98 RVA: 0x00004104 File Offset: 0x00002304
			// (set) Token: 0x06000063 RID: 99 RVA: 0x0000412D File Offset: 0x0000232D
			public unsafe string _baseUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__baseUri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer.ContentReader.NativeFieldInfoPtr__baseUri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeFieldInfoPtr__eCache;

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeFieldInfoPtr__aCache;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr__lineInfo;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeFieldInfoPtr__currentContainer;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeFieldInfoPtr__baseUri;

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XContainer_0;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XContainer_XmlReader_LoadOptions_0;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeMethodInfoPtr_ReadContentFrom_Public_Boolean_XContainer_XmlReader_0;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeMethodInfoPtr_ReadContentFrom_Public_Boolean_XContainer_XmlReader_LoadOptions_0;
		}

		// Token: 0x0200000B RID: 11
		[ObfuscatedName("System.Xml.Linq.XContainer/<Nodes>d__18")]
		public sealed class _Nodes_d__18 : Object
		{
			// Token: 0x06000064 RID: 100 RVA: 0x00004154 File Offset: 0x00002354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Nodes_d__18(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000065 RID: 101 RVA: 0x000041B4 File Offset: 0x000023B4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000066 RID: 102 RVA: 0x000041F8 File Offset: 0x000023F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153773, XrefRangeEnd = 1153787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000067 RID: 103 RVA: 0x00004248 File Offset: 0x00002448
			public unsafe XNode System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Xml_Linq_XNode__get_Current_Private_Virtual_Final_New_get_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNode>(intPtr3) : null;
				}
			}

			// Token: 0x06000068 RID: 104 RVA: 0x000042A0 File Offset: 0x000024A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153787, XrefRangeEnd = 1153793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000069 RID: 105 RVA: 0x000042E4 File Offset: 0x000024E4
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600006A RID: 106 RVA: 0x0000433C File Offset: 0x0000253C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153793, XrefRangeEnd = 1153795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<XNode> System_Collections_Generic_IEnumerable_System_Xml_Linq_XNode__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Xml_Linq_XNode__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_XNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<XNode>>(intPtr3) : null;
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00004394 File Offset: 0x00002594
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600006C RID: 108 RVA: 0x000043EC File Offset: 0x000025EC
			// Note: this type is marked as 'beforefieldinit'.
			static _Nodes_d__18()
			{
				Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XContainer>.NativeClassPtr, "<Nodes>d__18");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr);
				XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, "<>1__state");
				XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_XNode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, "<>2__current");
				XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, "<>l__initialThreadId");
				XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Public_XContainer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, "<>4__this");
				XContainer._Nodes_d__18.NativeFieldInfoPtr__n_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, "<n>5__2");
				XContainer._Nodes_d__18.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663352);
				XContainer._Nodes_d__18.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663353);
				XContainer._Nodes_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663354);
				XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Xml_Linq_XNode__get_Current_Private_Virtual_Final_New_get_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663355);
				XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663356);
				XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663357);
				XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Xml_Linq_XNode__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_XNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663358);
				XContainer._Nodes_d__18.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._Nodes_d__18>.NativeClassPtr, 100663359);
			}

			// Token: 0x0600006D RID: 109 RVA: 0x00002198 File Offset: 0x00000398
			public _Nodes_d__18(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x0600006E RID: 110 RVA: 0x0000451C File Offset: 0x0000271C
			// (set) Token: 0x0600006F RID: 111 RVA: 0x00004544 File Offset: 0x00002744
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000070 RID: 112 RVA: 0x00004568 File Offset: 0x00002768
			// (set) Token: 0x06000071 RID: 113 RVA: 0x0000459C File Offset: 0x0000279C
			public unsafe XNode field_Private_XNode_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_XNode_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_XNode_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000072 RID: 114 RVA: 0x000045C4 File Offset: 0x000027C4
			// (set) Token: 0x06000073 RID: 115 RVA: 0x000045EC File Offset: 0x000027EC
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000074 RID: 116 RVA: 0x00004610 File Offset: 0x00002810
			// (set) Token: 0x06000075 RID: 117 RVA: 0x00004644 File Offset: 0x00002844
			public unsafe XContainer field_Public_XContainer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Public_XContainer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XContainer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr_field_Public_XContainer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000076 RID: 118 RVA: 0x0000466C File Offset: 0x0000286C
			// (set) Token: 0x06000077 RID: 119 RVA: 0x000046A0 File Offset: 0x000028A0
			public unsafe XNode _n_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr__n_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._Nodes_d__18.NativeFieldInfoPtr__n_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_XNode_0;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_XContainer_0;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeFieldInfoPtr__n_5__2;

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Xml_Linq_XNode__get_Current_Private_Virtual_Final_New_get_XNode_0;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Xml_Linq_XNode__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_XNode_0;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200000C RID: 12
		[ObfuscatedName("System.Xml.Linq.XContainer/<GetElements>d__39")]
		public sealed class _GetElements_d__39 : Object
		{
			// Token: 0x06000078 RID: 120 RVA: 0x000046C8 File Offset: 0x000028C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetElements_d__39(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00004728 File Offset: 0x00002928
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600007A RID: 122 RVA: 0x0000476C File Offset: 0x0000296C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153795, XrefRangeEnd = 1153803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600007B RID: 123 RVA: 0x000047BC File Offset: 0x000029BC
			public unsafe XElement System.Collections.Generic.IEnumerator<System.Xml.Linq.XElement>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Xml_Linq_XElement__get_Current_Private_Virtual_Final_New_get_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr3) : null;
				}
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00004814 File Offset: 0x00002A14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153803, XrefRangeEnd = 1153809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600007D RID: 125 RVA: 0x00004858 File Offset: 0x00002A58
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600007E RID: 126 RVA: 0x000048B0 File Offset: 0x00002AB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153809, XrefRangeEnd = 1153818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<XElement> System_Collections_Generic_IEnumerable_System_Xml_Linq_XElement__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Xml_Linq_XElement__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_XElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<XElement>>(intPtr3) : null;
			}

			// Token: 0x0600007F RID: 127 RVA: 0x00004908 File Offset: 0x00002B08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00004960 File Offset: 0x00002B60
			// Note: this type is marked as 'beforefieldinit'.
			static _GetElements_d__39()
			{
				Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XContainer>.NativeClassPtr, "<GetElements>d__39");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr);
				XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, "<>1__state");
				XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_XElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, "<>2__current");
				XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, "<>l__initialThreadId");
				XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Public_XContainer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, "<>4__this");
				XContainer._GetElements_d__39.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, "name");
				XContainer._GetElements_d__39.NativeFieldInfoPtr___3__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, "<>3__name");
				XContainer._GetElements_d__39.NativeFieldInfoPtr__n_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, "<n>5__2");
				XContainer._GetElements_d__39.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663360);
				XContainer._GetElements_d__39.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663361);
				XContainer._GetElements_d__39.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663362);
				XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Xml_Linq_XElement__get_Current_Private_Virtual_Final_New_get_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663363);
				XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663364);
				XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663365);
				XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Xml_Linq_XElement__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_XElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663366);
				XContainer._GetElements_d__39.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainer._GetElements_d__39>.NativeClassPtr, 100663367);
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00002198 File Offset: 0x00000398
			public _GetElements_d__39(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000082 RID: 130 RVA: 0x00004AB8 File Offset: 0x00002CB8
			// (set) Token: 0x06000083 RID: 131 RVA: 0x00004AE0 File Offset: 0x00002CE0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000084 RID: 132 RVA: 0x00004B04 File Offset: 0x00002D04
			// (set) Token: 0x06000085 RID: 133 RVA: 0x00004B38 File Offset: 0x00002D38
			public unsafe XElement field_Private_XElement_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_XElement_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_XElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000086 RID: 134 RVA: 0x00004B60 File Offset: 0x00002D60
			// (set) Token: 0x06000087 RID: 135 RVA: 0x00004B88 File Offset: 0x00002D88
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000088 RID: 136 RVA: 0x00004BAC File Offset: 0x00002DAC
			// (set) Token: 0x06000089 RID: 137 RVA: 0x00004BE0 File Offset: 0x00002DE0
			public unsafe XContainer field_Public_XContainer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Public_XContainer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XContainer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_field_Public_XContainer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x0600008A RID: 138 RVA: 0x00004C08 File Offset: 0x00002E08
			// (set) Token: 0x0600008B RID: 139 RVA: 0x00004C3C File Offset: 0x00002E3C
			public unsafe XName name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600008C RID: 140 RVA: 0x00004C64 File Offset: 0x00002E64
			// (set) Token: 0x0600008D RID: 141 RVA: 0x00004C98 File Offset: 0x00002E98
			public unsafe XName __3__name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr___3__name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr___3__name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600008E RID: 142 RVA: 0x00004CC0 File Offset: 0x00002EC0
			// (set) Token: 0x0600008F RID: 143 RVA: 0x00004CF4 File Offset: 0x00002EF4
			public unsafe XNode _n_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr__n_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainer._GetElements_d__39.NativeFieldInfoPtr__n_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_XElement_0;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_XContainer_0;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeFieldInfoPtr___3__name;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeFieldInfoPtr__n_5__2;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Xml_Linq_XElement__get_Current_Private_Virtual_Final_New_get_XElement_0;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Xml_Linq_XElement__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_XElement_0;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
