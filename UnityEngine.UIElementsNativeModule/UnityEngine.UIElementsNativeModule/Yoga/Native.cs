using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Yoga
{
	// Token: 0x02000010 RID: 16
	public static class Native : Object
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002AA4 File Offset: 0x00000CA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161355, XrefRangeEnd = 1161357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr YGNodeNewWithConfig(IntPtr config)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeNewWithConfig_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002AF8 File Offset: 0x00000CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161357, XrefRangeEnd = 1161362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeFree(IntPtr ygNode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ygNode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeFree_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002B40 File Offset: 0x00000D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161362, XrefRangeEnd = 1161364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeFreeInternal(IntPtr ygNode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ygNode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeFreeInternal_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002B88 File Offset: 0x00000D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161364, XrefRangeEnd = 1161366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGSetManagedObject(IntPtr ygNode, YogaNode node)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ygNode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGSetManagedObject_Public_Static_Void_IntPtr_YogaNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002BE8 File Offset: 0x00000DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161366, XrefRangeEnd = 1161368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeSetConfig(IntPtr ygNode, IntPtr config)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ygNode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref config;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeSetConfig_Public_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002C40 File Offset: 0x00000E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161368, XrefRangeEnd = 1161370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr YGConfigGetDefault()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGConfigGetDefault_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002C84 File Offset: 0x00000E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161370, XrefRangeEnd = 1161372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr YGConfigNew()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGConfigNew_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002CC8 File Offset: 0x00000EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161372, XrefRangeEnd = 1161377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGConfigFree(IntPtr config)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGConfigFree_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002D10 File Offset: 0x00000F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161377, XrefRangeEnd = 1161379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGConfigFreeInternal(IntPtr config)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGConfigFreeInternal_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002D58 File Offset: 0x00000F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161379, XrefRangeEnd = 1161381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGConfigSetUseWebDefaults(IntPtr config, bool useWebDefaults)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useWebDefaults;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGConfigSetUseWebDefaults_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002DB0 File Offset: 0x00000FB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161381, XrefRangeEnd = 1161383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool YGConfigGetUseWebDefaults(IntPtr config)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGConfigGetUseWebDefaults_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002E04 File Offset: 0x00001004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161383, XrefRangeEnd = 1161385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGConfigSetPointScaleFactor(IntPtr config, float pixelsInPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsInPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGConfigSetPointScaleFactor_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002E5C File Offset: 0x0000105C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161385, XrefRangeEnd = 1161387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeInsertChild(IntPtr node, IntPtr child, uint index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref child;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeInsertChild_Public_Static_Void_IntPtr_IntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002EC8 File Offset: 0x000010C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161387, XrefRangeEnd = 1161389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeRemoveChild(IntPtr node, IntPtr child)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref child;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeRemoveChild_Public_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002F20 File Offset: 0x00001120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161389, XrefRangeEnd = 1161391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeCalculateLayout(IntPtr node, float availableWidth, float availableHeight, YogaDirection parentDirection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref availableWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref availableHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentDirection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeCalculateLayout_Public_Static_Void_IntPtr_Single_Single_YogaDirection_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002FA0 File Offset: 0x000011A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161391, XrefRangeEnd = 1161393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeMarkDirty(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeMarkDirty_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002FE8 File Offset: 0x000011E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161393, XrefRangeEnd = 1161395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool YGNodeIsDirty(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeIsDirty_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000303C File Offset: 0x0000123C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161395, XrefRangeEnd = 1161397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeCopyStyle(IntPtr dstNode, IntPtr srcNode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dstNode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcNode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeCopyStyle_Public_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003094 File Offset: 0x00001294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161397, XrefRangeEnd = 1161399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeSetMeasureFunc(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeSetMeasureFunc_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000030DC File Offset: 0x000012DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161399, XrefRangeEnd = 1161401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeRemoveMeasureFunc(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeRemoveMeasureFunc_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003124 File Offset: 0x00001324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161401, XrefRangeEnd = 1161402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeMeasureInvoke(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode, IntPtr returnValueAddress)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref returnValueAddress;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeMeasureInvoke_Public_Static_Void_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000031D0 File Offset: 0x000013D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161402, XrefRangeEnd = 1161403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeBaselineInvoke(YogaNode node, float width, float height, IntPtr returnValueAddress)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref returnValueAddress;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeBaselineInvoke_Public_Static_Void_YogaNode_Single_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003254 File Offset: 0x00001454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161403, XrefRangeEnd = 1161405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeSetHasNewLayout(IntPtr node, bool hasNewLayout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasNewLayout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeSetHasNewLayout_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000032AC File Offset: 0x000014AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161405, XrefRangeEnd = 1161407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool YGNodeGetHasNewLayout(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeGetHasNewLayout_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003300 File Offset: 0x00001500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161407, XrefRangeEnd = 1161409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static YogaDirection YGNodeStyleGetDirection(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleGetDirection_Public_Static_YogaDirection_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003354 File Offset: 0x00001554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161409, XrefRangeEnd = 1161411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlexDirection(IntPtr node, YogaFlexDirection flexDirection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flexDirection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlexDirection_Public_Static_Void_IntPtr_YogaFlexDirection_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000033AC File Offset: 0x000015AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161411, XrefRangeEnd = 1161413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetJustifyContent(IntPtr node, YogaJustify justifyContent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref justifyContent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetJustifyContent_Public_Static_Void_IntPtr_YogaJustify_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003404 File Offset: 0x00001604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161413, XrefRangeEnd = 1161415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetAlignContent(IntPtr node, YogaAlign alignContent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignContent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetAlignContent_Public_Static_Void_IntPtr_YogaAlign_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000345C File Offset: 0x0000165C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161415, XrefRangeEnd = 1161417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetAlignItems(IntPtr node, YogaAlign alignItems)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignItems;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetAlignItems_Public_Static_Void_IntPtr_YogaAlign_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000034B4 File Offset: 0x000016B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161417, XrefRangeEnd = 1161419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetAlignSelf(IntPtr node, YogaAlign alignSelf)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignSelf;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetAlignSelf_Public_Static_Void_IntPtr_YogaAlign_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000350C File Offset: 0x0000170C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161419, XrefRangeEnd = 1161421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetPositionType(IntPtr node, YogaPositionType positionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetPositionType_Public_Static_Void_IntPtr_YogaPositionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003564 File Offset: 0x00001764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161421, XrefRangeEnd = 1161423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlexWrap(IntPtr node, YogaWrap flexWrap)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flexWrap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlexWrap_Public_Static_Void_IntPtr_YogaWrap_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000035BC File Offset: 0x000017BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161423, XrefRangeEnd = 1161425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetOverflow(IntPtr node, YogaOverflow flexWrap)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flexWrap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetOverflow_Public_Static_Void_IntPtr_YogaOverflow_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003614 File Offset: 0x00001814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161425, XrefRangeEnd = 1161427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetDisplay(IntPtr node, YogaDisplay display)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref display;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetDisplay_Public_Static_Void_IntPtr_YogaDisplay_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000366C File Offset: 0x0000186C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161427, XrefRangeEnd = 1161429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlex(IntPtr node, float flex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlex_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000036C4 File Offset: 0x000018C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161429, XrefRangeEnd = 1161431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlexGrow(IntPtr node, float flexGrow)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flexGrow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlexGrow_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000371C File Offset: 0x0000191C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161431, XrefRangeEnd = 1161433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlexShrink(IntPtr node, float flexShrink)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flexShrink;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlexShrink_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003774 File Offset: 0x00001974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161433, XrefRangeEnd = 1161435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlexBasis(IntPtr node, float flexBasis)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flexBasis;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlexBasis_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000037CC File Offset: 0x000019CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161435, XrefRangeEnd = 1161437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlexBasisPercent(IntPtr node, float flexBasis)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flexBasis;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlexBasisPercent_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003824 File Offset: 0x00001A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161437, XrefRangeEnd = 1161439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetFlexBasisAuto(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetFlexBasisAuto_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000386C File Offset: 0x00001A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161439, XrefRangeEnd = 1161441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetWidth(IntPtr node, float width)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetWidth_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000038C4 File Offset: 0x00001AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161441, XrefRangeEnd = 1161443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetWidthPercent(IntPtr node, float width)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetWidthPercent_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000391C File Offset: 0x00001B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161443, XrefRangeEnd = 1161445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetWidthAuto(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetWidthAuto_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003964 File Offset: 0x00001B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161445, XrefRangeEnd = 1161447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetHeight(IntPtr node, float height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetHeight_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000039BC File Offset: 0x00001BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161447, XrefRangeEnd = 1161449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetHeightPercent(IntPtr node, float height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetHeightPercent_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003A14 File Offset: 0x00001C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161449, XrefRangeEnd = 1161451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetHeightAuto(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetHeightAuto_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003A5C File Offset: 0x00001C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161451, XrefRangeEnd = 1161453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMinWidth(IntPtr node, float minWidth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMinWidth_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003AB4 File Offset: 0x00001CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161453, XrefRangeEnd = 1161455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMinWidthPercent(IntPtr node, float minWidth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMinWidthPercent_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003B0C File Offset: 0x00001D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161455, XrefRangeEnd = 1161457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMinHeight(IntPtr node, float minHeight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMinHeight_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003B64 File Offset: 0x00001D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161457, XrefRangeEnd = 1161459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMinHeightPercent(IntPtr node, float minHeight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMinHeightPercent_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003BBC File Offset: 0x00001DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161459, XrefRangeEnd = 1161461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMaxWidth(IntPtr node, float maxWidth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMaxWidth_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003C14 File Offset: 0x00001E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161461, XrefRangeEnd = 1161463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMaxWidthPercent(IntPtr node, float maxWidth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMaxWidthPercent_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003C6C File Offset: 0x00001E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161463, XrefRangeEnd = 1161465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMaxHeight(IntPtr node, float maxHeight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMaxHeight_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003CC4 File Offset: 0x00001EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161465, XrefRangeEnd = 1161467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMaxHeightPercent(IntPtr node, float maxHeight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMaxHeightPercent_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003D1C File Offset: 0x00001F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161467, XrefRangeEnd = 1161469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetPosition(IntPtr node, YogaEdge edge, float position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetPosition_Public_Static_Void_IntPtr_YogaEdge_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003D88 File Offset: 0x00001F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161469, XrefRangeEnd = 1161471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetPositionPercent(IntPtr node, YogaEdge edge, float position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetPositionPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003DF4 File Offset: 0x00001FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161471, XrefRangeEnd = 1161473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMargin(IntPtr node, YogaEdge edge, float margin)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref margin;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMargin_Public_Static_Void_IntPtr_YogaEdge_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003E60 File Offset: 0x00002060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161473, XrefRangeEnd = 1161475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMarginPercent(IntPtr node, YogaEdge edge, float margin)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref margin;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMarginPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003ECC File Offset: 0x000020CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161475, XrefRangeEnd = 1161477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetMarginAuto(IntPtr node, YogaEdge edge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetMarginAuto_Public_Static_Void_IntPtr_YogaEdge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003F24 File Offset: 0x00002124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161477, XrefRangeEnd = 1161479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetPadding(IntPtr node, YogaEdge edge, float padding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref padding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetPadding_Public_Static_Void_IntPtr_YogaEdge_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003F90 File Offset: 0x00002190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161479, XrefRangeEnd = 1161481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetPaddingPercent(IntPtr node, YogaEdge edge, float padding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref padding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetPaddingPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003FFC File Offset: 0x000021FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161481, XrefRangeEnd = 1161483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void YGNodeStyleSetBorder(IntPtr node, YogaEdge edge, float border)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref border;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeStyleSetBorder_Public_Static_Void_IntPtr_YogaEdge_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004068 File Offset: 0x00002268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161483, XrefRangeEnd = 1161485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetLeft(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetLeft_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000040BC File Offset: 0x000022BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161485, XrefRangeEnd = 1161487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetTop(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetTop_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004110 File Offset: 0x00002310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161487, XrefRangeEnd = 1161489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetRight(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetRight_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004164 File Offset: 0x00002364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161489, XrefRangeEnd = 1161491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetBottom(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetBottom_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000041B8 File Offset: 0x000023B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161491, XrefRangeEnd = 1161493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetWidth(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetWidth_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000420C File Offset: 0x0000240C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161493, XrefRangeEnd = 1161495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetHeight(IntPtr node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetHeight_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004260 File Offset: 0x00002460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161495, XrefRangeEnd = 1161497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetMargin(IntPtr node, YogaEdge edge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetMargin_Public_Static_Single_IntPtr_YogaEdge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000042C8 File Offset: 0x000024C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161497, XrefRangeEnd = 1161499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetPadding(IntPtr node, YogaEdge edge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetPadding_Public_Static_Single_IntPtr_YogaEdge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004330 File Offset: 0x00002530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161499, XrefRangeEnd = 1161501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float YGNodeLayoutGetBorder(IntPtr node, YogaEdge edge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Native.NativeMethodInfoPtr_YGNodeLayoutGetBorder_Public_Static_Single_IntPtr_YogaEdge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004398 File Offset: 0x00002598
		// Note: this type is marked as 'beforefieldinit'.
		static Native()
		{
			Il2CppClassPointerStore<Native>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.Yoga", "Native");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Native>.NativeClassPtr);
			Native.NativeMethodInfoPtr_YGNodeNewWithConfig_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663313);
			Native.NativeMethodInfoPtr_YGNodeFree_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663314);
			Native.NativeMethodInfoPtr_YGNodeFreeInternal_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663315);
			Native.NativeMethodInfoPtr_YGSetManagedObject_Public_Static_Void_IntPtr_YogaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663316);
			Native.NativeMethodInfoPtr_YGNodeSetConfig_Public_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663317);
			Native.NativeMethodInfoPtr_YGConfigGetDefault_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663318);
			Native.NativeMethodInfoPtr_YGConfigNew_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663319);
			Native.NativeMethodInfoPtr_YGConfigFree_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663320);
			Native.NativeMethodInfoPtr_YGConfigFreeInternal_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663321);
			Native.NativeMethodInfoPtr_YGConfigSetUseWebDefaults_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663322);
			Native.NativeMethodInfoPtr_YGConfigGetUseWebDefaults_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663323);
			Native.NativeMethodInfoPtr_YGConfigSetPointScaleFactor_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663324);
			Native.NativeMethodInfoPtr_YGNodeInsertChild_Public_Static_Void_IntPtr_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663325);
			Native.NativeMethodInfoPtr_YGNodeRemoveChild_Public_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663326);
			Native.NativeMethodInfoPtr_YGNodeCalculateLayout_Public_Static_Void_IntPtr_Single_Single_YogaDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663327);
			Native.NativeMethodInfoPtr_YGNodeMarkDirty_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663328);
			Native.NativeMethodInfoPtr_YGNodeIsDirty_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663329);
			Native.NativeMethodInfoPtr_YGNodeCopyStyle_Public_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663330);
			Native.NativeMethodInfoPtr_YGNodeSetMeasureFunc_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663331);
			Native.NativeMethodInfoPtr_YGNodeRemoveMeasureFunc_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663332);
			Native.NativeMethodInfoPtr_YGNodeMeasureInvoke_Public_Static_Void_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663333);
			Native.NativeMethodInfoPtr_YGNodeBaselineInvoke_Public_Static_Void_YogaNode_Single_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663334);
			Native.NativeMethodInfoPtr_YGNodeSetHasNewLayout_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663335);
			Native.NativeMethodInfoPtr_YGNodeGetHasNewLayout_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663336);
			Native.NativeMethodInfoPtr_YGNodeStyleGetDirection_Public_Static_YogaDirection_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663337);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlexDirection_Public_Static_Void_IntPtr_YogaFlexDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663338);
			Native.NativeMethodInfoPtr_YGNodeStyleSetJustifyContent_Public_Static_Void_IntPtr_YogaJustify_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663339);
			Native.NativeMethodInfoPtr_YGNodeStyleSetAlignContent_Public_Static_Void_IntPtr_YogaAlign_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663340);
			Native.NativeMethodInfoPtr_YGNodeStyleSetAlignItems_Public_Static_Void_IntPtr_YogaAlign_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663341);
			Native.NativeMethodInfoPtr_YGNodeStyleSetAlignSelf_Public_Static_Void_IntPtr_YogaAlign_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663342);
			Native.NativeMethodInfoPtr_YGNodeStyleSetPositionType_Public_Static_Void_IntPtr_YogaPositionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663343);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlexWrap_Public_Static_Void_IntPtr_YogaWrap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663344);
			Native.NativeMethodInfoPtr_YGNodeStyleSetOverflow_Public_Static_Void_IntPtr_YogaOverflow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663345);
			Native.NativeMethodInfoPtr_YGNodeStyleSetDisplay_Public_Static_Void_IntPtr_YogaDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663346);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlex_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663347);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlexGrow_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663348);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlexShrink_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663349);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlexBasis_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663350);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlexBasisPercent_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663351);
			Native.NativeMethodInfoPtr_YGNodeStyleSetFlexBasisAuto_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663352);
			Native.NativeMethodInfoPtr_YGNodeStyleSetWidth_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663353);
			Native.NativeMethodInfoPtr_YGNodeStyleSetWidthPercent_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663354);
			Native.NativeMethodInfoPtr_YGNodeStyleSetWidthAuto_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663355);
			Native.NativeMethodInfoPtr_YGNodeStyleSetHeight_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663356);
			Native.NativeMethodInfoPtr_YGNodeStyleSetHeightPercent_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663357);
			Native.NativeMethodInfoPtr_YGNodeStyleSetHeightAuto_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663358);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMinWidth_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663359);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMinWidthPercent_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663360);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMinHeight_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663361);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMinHeightPercent_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663362);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMaxWidth_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663363);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMaxWidthPercent_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663364);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMaxHeight_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663365);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMaxHeightPercent_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663366);
			Native.NativeMethodInfoPtr_YGNodeStyleSetPosition_Public_Static_Void_IntPtr_YogaEdge_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663367);
			Native.NativeMethodInfoPtr_YGNodeStyleSetPositionPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663368);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMargin_Public_Static_Void_IntPtr_YogaEdge_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663369);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMarginPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663370);
			Native.NativeMethodInfoPtr_YGNodeStyleSetMarginAuto_Public_Static_Void_IntPtr_YogaEdge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663371);
			Native.NativeMethodInfoPtr_YGNodeStyleSetPadding_Public_Static_Void_IntPtr_YogaEdge_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663372);
			Native.NativeMethodInfoPtr_YGNodeStyleSetPaddingPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663373);
			Native.NativeMethodInfoPtr_YGNodeStyleSetBorder_Public_Static_Void_IntPtr_YogaEdge_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663374);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetLeft_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663375);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetTop_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663376);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetRight_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663377);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetBottom_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663378);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetWidth_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663379);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetHeight_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663380);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetMargin_Public_Static_Single_IntPtr_YogaEdge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663381);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetPadding_Public_Static_Single_IntPtr_YogaEdge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663382);
			Native.NativeMethodInfoPtr_YGNodeLayoutGetBorder_Public_Static_Single_IntPtr_YogaEdge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Native>.NativeClassPtr, 100663383);
			Native.YGNodeNewDelegateField = IL2CPP.ResolveICall<Native.YGNodeNewDelegate>("UnityEngine.Yoga.Native::YGNodeNew");
			Native.YGNodeResetDelegateField = IL2CPP.ResolveICall<Native.YGNodeResetDelegate>("UnityEngine.Yoga.Native::YGNodeReset");
			Native.YGNodeGetInstanceCountDelegateField = IL2CPP.ResolveICall<Native.YGNodeGetInstanceCountDelegate>("UnityEngine.Yoga.Native::YGNodeGetInstanceCount");
			Native.YGConfigGetInstanceCountDelegateField = IL2CPP.ResolveICall<Native.YGConfigGetInstanceCountDelegate>("UnityEngine.Yoga.Native::YGConfigGetInstanceCount");
			Native.YGConfigSetExperimentalFeatureEnabledDelegateField = IL2CPP.ResolveICall<Native.YGConfigSetExperimentalFeatureEnabledDelegate>("UnityEngine.Yoga.Native::YGConfigSetExperimentalFeatureEnabled");
			Native.YGConfigIsExperimentalFeatureEnabledDelegateField = IL2CPP.ResolveICall<Native.YGConfigIsExperimentalFeatureEnabledDelegate>("UnityEngine.Yoga.Native::YGConfigIsExperimentalFeatureEnabled");
			Native.YGConfigGetPointScaleFactorDelegateField = IL2CPP.ResolveICall<Native.YGConfigGetPointScaleFactorDelegate>("UnityEngine.Yoga.Native::YGConfigGetPointScaleFactor");
			Native.YGNodePrintDelegateField = IL2CPP.ResolveICall<Native.YGNodePrintDelegate>("UnityEngine.Yoga.Native::YGNodePrint");
			Native.YGNodeSetBaselineFuncDelegateField = IL2CPP.ResolveICall<Native.YGNodeSetBaselineFuncDelegate>("UnityEngine.Yoga.Native::YGNodeSetBaselineFunc");
			Native.YGNodeRemoveBaselineFuncDelegateField = IL2CPP.ResolveICall<Native.YGNodeRemoveBaselineFuncDelegate>("UnityEngine.Yoga.Native::YGNodeRemoveBaselineFunc");
			Native.YGNodeStyleSetDirectionDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleSetDirectionDelegate>("UnityEngine.Yoga.Native::YGNodeStyleSetDirection");
			Native.YGNodeStyleGetFlexDirectionDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetFlexDirectionDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetFlexDirection");
			Native.YGNodeStyleGetJustifyContentDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetJustifyContentDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetJustifyContent");
			Native.YGNodeStyleGetAlignContentDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetAlignContentDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetAlignContent");
			Native.YGNodeStyleGetAlignItemsDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetAlignItemsDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetAlignItems");
			Native.YGNodeStyleGetAlignSelfDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetAlignSelfDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetAlignSelf");
			Native.YGNodeStyleGetPositionTypeDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetPositionTypeDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetPositionType");
			Native.YGNodeStyleGetFlexWrapDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetFlexWrapDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetFlexWrap");
			Native.YGNodeStyleGetOverflowDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetOverflowDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetOverflow");
			Native.YGNodeStyleGetDisplayDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetDisplayDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetDisplay");
			Native.YGNodeStyleGetFlexGrowDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetFlexGrowDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetFlexGrow");
			Native.YGNodeStyleGetFlexShrinkDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetFlexShrinkDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetFlexShrink");
			Native.YGNodeGetComputedFlexBasisDelegateField = IL2CPP.ResolveICall<Native.YGNodeGetComputedFlexBasisDelegate>("UnityEngine.Yoga.Native::YGNodeGetComputedFlexBasis");
			Native.YGNodeStyleSetAspectRatioDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleSetAspectRatioDelegate>("UnityEngine.Yoga.Native::YGNodeStyleSetAspectRatio");
			Native.YGNodeStyleGetAspectRatioDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetAspectRatioDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetAspectRatio");
			Native.YGNodeStyleGetBorderDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetBorderDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetBorder");
			Native.YGNodeLayoutGetDirectionDelegateField = IL2CPP.ResolveICall<Native.YGNodeLayoutGetDirectionDelegate>("UnityEngine.Yoga.Native::YGNodeLayoutGetDirection");
			Native.YGNodeStyleGetFlexBasis_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetFlexBasis_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetFlexBasis_Injected");
			Native.YGNodeStyleGetWidth_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetWidth_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetWidth_Injected");
			Native.YGNodeStyleGetHeight_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetHeight_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetHeight_Injected");
			Native.YGNodeStyleGetMinWidth_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetMinWidth_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetMinWidth_Injected");
			Native.YGNodeStyleGetMinHeight_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetMinHeight_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetMinHeight_Injected");
			Native.YGNodeStyleGetMaxWidth_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetMaxWidth_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetMaxWidth_Injected");
			Native.YGNodeStyleGetMaxHeight_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetMaxHeight_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetMaxHeight_Injected");
			Native.YGNodeStyleGetPosition_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetPosition_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetPosition_Injected");
			Native.YGNodeStyleGetMargin_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetMargin_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetMargin_Injected");
			Native.YGNodeStyleGetPadding_InjectedDelegateField = IL2CPP.ResolveICall<Native.YGNodeStyleGetPadding_InjectedDelegate>("UnityEngine.Yoga.Native::YGNodeStyleGetPadding_Injected");
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000025A7 File Offset: 0x000007A7
		public Native(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004B7F File Offset: 0x00002D7F
		public static IntPtr YGNodeNew()
		{
			return Native.YGNodeNewDelegateField();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004B8B File Offset: 0x00002D8B
		public static void YGNodeReset(IntPtr node)
		{
			Native.YGNodeResetDelegateField(node);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004B9B File Offset: 0x00002D9B
		public static int YGNodeGetInstanceCount()
		{
			return Native.YGNodeGetInstanceCountDelegateField();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004BA7 File Offset: 0x00002DA7
		public static int YGConfigGetInstanceCount()
		{
			return Native.YGConfigGetInstanceCountDelegateField();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004BB3 File Offset: 0x00002DB3
		public static void YGConfigSetExperimentalFeatureEnabled(IntPtr config, YogaExperimentalFeature feature, bool enabled)
		{
			Native.YGConfigSetExperimentalFeatureEnabledDelegateField(config, feature, enabled);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004BCB File Offset: 0x00002DCB
		public static bool YGConfigIsExperimentalFeatureEnabled(IntPtr config, YogaExperimentalFeature feature)
		{
			return Native.YGConfigIsExperimentalFeatureEnabledDelegateField(config, feature);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004BDF File Offset: 0x00002DDF
		public static float YGConfigGetPointScaleFactor(IntPtr config)
		{
			return Native.YGConfigGetPointScaleFactorDelegateField(config);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004BEF File Offset: 0x00002DEF
		public static void YGNodePrint(IntPtr node, YogaPrintOptions options)
		{
			Native.YGNodePrintDelegateField(node, options);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004C03 File Offset: 0x00002E03
		public static void YGNodeSetBaselineFunc(IntPtr node)
		{
			Native.YGNodeSetBaselineFuncDelegateField(node);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004C13 File Offset: 0x00002E13
		public static void YGNodeRemoveBaselineFunc(IntPtr node)
		{
			Native.YGNodeRemoveBaselineFuncDelegateField(node);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004C23 File Offset: 0x00002E23
		public static void YGNodeStyleSetDirection(IntPtr node, YogaDirection direction)
		{
			Native.YGNodeStyleSetDirectionDelegateField(node, direction);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004C37 File Offset: 0x00002E37
		public static YogaFlexDirection YGNodeStyleGetFlexDirection(IntPtr node)
		{
			return Native.YGNodeStyleGetFlexDirectionDelegateField(node);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004C47 File Offset: 0x00002E47
		public static YogaJustify YGNodeStyleGetJustifyContent(IntPtr node)
		{
			return Native.YGNodeStyleGetJustifyContentDelegateField(node);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004C57 File Offset: 0x00002E57
		public static YogaAlign YGNodeStyleGetAlignContent(IntPtr node)
		{
			return Native.YGNodeStyleGetAlignContentDelegateField(node);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004C67 File Offset: 0x00002E67
		public static YogaAlign YGNodeStyleGetAlignItems(IntPtr node)
		{
			return Native.YGNodeStyleGetAlignItemsDelegateField(node);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004C77 File Offset: 0x00002E77
		public static YogaAlign YGNodeStyleGetAlignSelf(IntPtr node)
		{
			return Native.YGNodeStyleGetAlignSelfDelegateField(node);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004C87 File Offset: 0x00002E87
		public static YogaPositionType YGNodeStyleGetPositionType(IntPtr node)
		{
			return Native.YGNodeStyleGetPositionTypeDelegateField(node);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004C97 File Offset: 0x00002E97
		public static YogaWrap YGNodeStyleGetFlexWrap(IntPtr node)
		{
			return Native.YGNodeStyleGetFlexWrapDelegateField(node);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004CA7 File Offset: 0x00002EA7
		public static YogaOverflow YGNodeStyleGetOverflow(IntPtr node)
		{
			return Native.YGNodeStyleGetOverflowDelegateField(node);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004CB7 File Offset: 0x00002EB7
		public static YogaDisplay YGNodeStyleGetDisplay(IntPtr node)
		{
			return Native.YGNodeStyleGetDisplayDelegateField(node);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004CC7 File Offset: 0x00002EC7
		public static float YGNodeStyleGetFlexGrow(IntPtr node)
		{
			return Native.YGNodeStyleGetFlexGrowDelegateField(node);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004CD7 File Offset: 0x00002ED7
		public static float YGNodeStyleGetFlexShrink(IntPtr node)
		{
			return Native.YGNodeStyleGetFlexShrinkDelegateField(node);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004CE8 File Offset: 0x00002EE8
		public static YogaValue YGNodeStyleGetFlexBasis(IntPtr node)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetFlexBasis_Injected(node, out yogaValue);
			return yogaValue;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004CFE File Offset: 0x00002EFE
		public static float YGNodeGetComputedFlexBasis(IntPtr node)
		{
			return Native.YGNodeGetComputedFlexBasisDelegateField(node);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004D10 File Offset: 0x00002F10
		public static YogaValue YGNodeStyleGetWidth(IntPtr node)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetWidth_Injected(node, out yogaValue);
			return yogaValue;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004D28 File Offset: 0x00002F28
		public static YogaValue YGNodeStyleGetHeight(IntPtr node)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetHeight_Injected(node, out yogaValue);
			return yogaValue;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004D40 File Offset: 0x00002F40
		public static YogaValue YGNodeStyleGetMinWidth(IntPtr node)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetMinWidth_Injected(node, out yogaValue);
			return yogaValue;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004D58 File Offset: 0x00002F58
		public static YogaValue YGNodeStyleGetMinHeight(IntPtr node)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetMinHeight_Injected(node, out yogaValue);
			return yogaValue;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004D70 File Offset: 0x00002F70
		public static YogaValue YGNodeStyleGetMaxWidth(IntPtr node)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetMaxWidth_Injected(node, out yogaValue);
			return yogaValue;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004D88 File Offset: 0x00002F88
		public static YogaValue YGNodeStyleGetMaxHeight(IntPtr node)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetMaxHeight_Injected(node, out yogaValue);
			return yogaValue;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004D9E File Offset: 0x00002F9E
		public static void YGNodeStyleSetAspectRatio(IntPtr node, float aspectRatio)
		{
			Native.YGNodeStyleSetAspectRatioDelegateField(node, aspectRatio);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004DB2 File Offset: 0x00002FB2
		public static float YGNodeStyleGetAspectRatio(IntPtr node)
		{
			return Native.YGNodeStyleGetAspectRatioDelegateField(node);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004DC4 File Offset: 0x00002FC4
		public static YogaValue YGNodeStyleGetPosition(IntPtr node, YogaEdge edge)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetPosition_Injected(node, edge, out yogaValue);
			return yogaValue;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004DDC File Offset: 0x00002FDC
		public static YogaValue YGNodeStyleGetMargin(IntPtr node, YogaEdge edge)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetMargin_Injected(node, edge, out yogaValue);
			return yogaValue;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004DF4 File Offset: 0x00002FF4
		public static YogaValue YGNodeStyleGetPadding(IntPtr node, YogaEdge edge)
		{
			YogaValue yogaValue;
			Native.YGNodeStyleGetPadding_Injected(node, edge, out yogaValue);
			return yogaValue;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004E0B File Offset: 0x0000300B
		public static float YGNodeStyleGetBorder(IntPtr node, YogaEdge edge)
		{
			return Native.YGNodeStyleGetBorderDelegateField(node, edge);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004E1F File Offset: 0x0000301F
		public static YogaDirection YGNodeLayoutGetDirection(IntPtr node)
		{
			return Native.YGNodeLayoutGetDirectionDelegateField(node);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004E2F File Offset: 0x0000302F
		public static void YGNodeStyleGetFlexBasis_Injected(IntPtr node, out YogaValue ret)
		{
			Native.YGNodeStyleGetFlexBasis_InjectedDelegateField(node, out ret);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004E43 File Offset: 0x00003043
		public static void YGNodeStyleGetWidth_Injected(IntPtr node, out YogaValue ret)
		{
			Native.YGNodeStyleGetWidth_InjectedDelegateField(node, out ret);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004E57 File Offset: 0x00003057
		public static void YGNodeStyleGetHeight_Injected(IntPtr node, out YogaValue ret)
		{
			Native.YGNodeStyleGetHeight_InjectedDelegateField(node, out ret);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004E6B File Offset: 0x0000306B
		public static void YGNodeStyleGetMinWidth_Injected(IntPtr node, out YogaValue ret)
		{
			Native.YGNodeStyleGetMinWidth_InjectedDelegateField(node, out ret);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004E7F File Offset: 0x0000307F
		public static void YGNodeStyleGetMinHeight_Injected(IntPtr node, out YogaValue ret)
		{
			Native.YGNodeStyleGetMinHeight_InjectedDelegateField(node, out ret);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004E93 File Offset: 0x00003093
		public static void YGNodeStyleGetMaxWidth_Injected(IntPtr node, out YogaValue ret)
		{
			Native.YGNodeStyleGetMaxWidth_InjectedDelegateField(node, out ret);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004EA7 File Offset: 0x000030A7
		public static void YGNodeStyleGetMaxHeight_Injected(IntPtr node, out YogaValue ret)
		{
			Native.YGNodeStyleGetMaxHeight_InjectedDelegateField(node, out ret);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004EBB File Offset: 0x000030BB
		public static void YGNodeStyleGetPosition_Injected(IntPtr node, YogaEdge edge, out YogaValue ret)
		{
			Native.YGNodeStyleGetPosition_InjectedDelegateField(node, edge, out ret);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004ED3 File Offset: 0x000030D3
		public static void YGNodeStyleGetMargin_Injected(IntPtr node, YogaEdge edge, out YogaValue ret)
		{
			Native.YGNodeStyleGetMargin_InjectedDelegateField(node, edge, out ret);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004EEB File Offset: 0x000030EB
		public static void YGNodeStyleGetPadding_Injected(IntPtr node, YogaEdge edge, out YogaValue ret)
		{
			Native.YGNodeStyleGetPadding_InjectedDelegateField(node, edge, out ret);
		}

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeNewWithConfig_Public_Static_IntPtr_IntPtr_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeFree_Public_Static_Void_IntPtr_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeFreeInternal_Private_Static_Void_IntPtr_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_YGSetManagedObject_Public_Static_Void_IntPtr_YogaNode_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeSetConfig_Public_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_YGConfigGetDefault_Public_Static_IntPtr_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_YGConfigNew_Public_Static_IntPtr_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_YGConfigFree_Public_Static_Void_IntPtr_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_YGConfigFreeInternal_Private_Static_Void_IntPtr_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_YGConfigSetUseWebDefaults_Public_Static_Void_IntPtr_Boolean_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_YGConfigGetUseWebDefaults_Public_Static_Boolean_IntPtr_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_YGConfigSetPointScaleFactor_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeInsertChild_Public_Static_Void_IntPtr_IntPtr_UInt32_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeRemoveChild_Public_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeCalculateLayout_Public_Static_Void_IntPtr_Single_Single_YogaDirection_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeMarkDirty_Public_Static_Void_IntPtr_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeIsDirty_Public_Static_Boolean_IntPtr_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeCopyStyle_Public_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeSetMeasureFunc_Public_Static_Void_IntPtr_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeRemoveMeasureFunc_Public_Static_Void_IntPtr_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeMeasureInvoke_Public_Static_Void_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_IntPtr_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeBaselineInvoke_Public_Static_Void_YogaNode_Single_Single_IntPtr_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeSetHasNewLayout_Public_Static_Void_IntPtr_Boolean_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeGetHasNewLayout_Public_Static_Boolean_IntPtr_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleGetDirection_Public_Static_YogaDirection_IntPtr_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlexDirection_Public_Static_Void_IntPtr_YogaFlexDirection_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetJustifyContent_Public_Static_Void_IntPtr_YogaJustify_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetAlignContent_Public_Static_Void_IntPtr_YogaAlign_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetAlignItems_Public_Static_Void_IntPtr_YogaAlign_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetAlignSelf_Public_Static_Void_IntPtr_YogaAlign_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetPositionType_Public_Static_Void_IntPtr_YogaPositionType_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlexWrap_Public_Static_Void_IntPtr_YogaWrap_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetOverflow_Public_Static_Void_IntPtr_YogaOverflow_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetDisplay_Public_Static_Void_IntPtr_YogaDisplay_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlex_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlexGrow_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlexShrink_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlexBasis_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlexBasisPercent_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetFlexBasisAuto_Public_Static_Void_IntPtr_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetWidth_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetWidthPercent_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetWidthAuto_Public_Static_Void_IntPtr_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetHeight_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetHeightPercent_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetHeightAuto_Public_Static_Void_IntPtr_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMinWidth_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMinWidthPercent_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMinHeight_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMinHeightPercent_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMaxWidth_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMaxWidthPercent_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMaxHeight_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMaxHeightPercent_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetPosition_Public_Static_Void_IntPtr_YogaEdge_Single_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetPositionPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMargin_Public_Static_Void_IntPtr_YogaEdge_Single_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMarginPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetMarginAuto_Public_Static_Void_IntPtr_YogaEdge_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetPadding_Public_Static_Void_IntPtr_YogaEdge_Single_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetPaddingPercent_Public_Static_Void_IntPtr_YogaEdge_Single_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeStyleSetBorder_Public_Static_Void_IntPtr_YogaEdge_Single_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetLeft_Public_Static_Single_IntPtr_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetTop_Public_Static_Single_IntPtr_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetRight_Public_Static_Single_IntPtr_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetBottom_Public_Static_Single_IntPtr_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetWidth_Public_Static_Single_IntPtr_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetHeight_Public_Static_Single_IntPtr_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetMargin_Public_Static_Single_IntPtr_YogaEdge_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetPadding_Public_Static_Single_IntPtr_YogaEdge_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_YGNodeLayoutGetBorder_Public_Static_Single_IntPtr_YogaEdge_0;

		// Token: 0x04000089 RID: 137
		private static readonly Native.YGNodeNewDelegate YGNodeNewDelegateField;

		// Token: 0x0400008A RID: 138
		private static readonly Native.YGNodeResetDelegate YGNodeResetDelegateField;

		// Token: 0x0400008B RID: 139
		private static readonly Native.YGNodeGetInstanceCountDelegate YGNodeGetInstanceCountDelegateField;

		// Token: 0x0400008C RID: 140
		private static readonly Native.YGConfigGetInstanceCountDelegate YGConfigGetInstanceCountDelegateField;

		// Token: 0x0400008D RID: 141
		private static readonly Native.YGConfigSetExperimentalFeatureEnabledDelegate YGConfigSetExperimentalFeatureEnabledDelegateField;

		// Token: 0x0400008E RID: 142
		private static readonly Native.YGConfigIsExperimentalFeatureEnabledDelegate YGConfigIsExperimentalFeatureEnabledDelegateField;

		// Token: 0x0400008F RID: 143
		private static readonly Native.YGConfigGetPointScaleFactorDelegate YGConfigGetPointScaleFactorDelegateField;

		// Token: 0x04000090 RID: 144
		private static readonly Native.YGNodePrintDelegate YGNodePrintDelegateField;

		// Token: 0x04000091 RID: 145
		private static readonly Native.YGNodeSetBaselineFuncDelegate YGNodeSetBaselineFuncDelegateField;

		// Token: 0x04000092 RID: 146
		private static readonly Native.YGNodeRemoveBaselineFuncDelegate YGNodeRemoveBaselineFuncDelegateField;

		// Token: 0x04000093 RID: 147
		private static readonly Native.YGNodeStyleSetDirectionDelegate YGNodeStyleSetDirectionDelegateField;

		// Token: 0x04000094 RID: 148
		private static readonly Native.YGNodeStyleGetFlexDirectionDelegate YGNodeStyleGetFlexDirectionDelegateField;

		// Token: 0x04000095 RID: 149
		private static readonly Native.YGNodeStyleGetJustifyContentDelegate YGNodeStyleGetJustifyContentDelegateField;

		// Token: 0x04000096 RID: 150
		private static readonly Native.YGNodeStyleGetAlignContentDelegate YGNodeStyleGetAlignContentDelegateField;

		// Token: 0x04000097 RID: 151
		private static readonly Native.YGNodeStyleGetAlignItemsDelegate YGNodeStyleGetAlignItemsDelegateField;

		// Token: 0x04000098 RID: 152
		private static readonly Native.YGNodeStyleGetAlignSelfDelegate YGNodeStyleGetAlignSelfDelegateField;

		// Token: 0x04000099 RID: 153
		private static readonly Native.YGNodeStyleGetPositionTypeDelegate YGNodeStyleGetPositionTypeDelegateField;

		// Token: 0x0400009A RID: 154
		private static readonly Native.YGNodeStyleGetFlexWrapDelegate YGNodeStyleGetFlexWrapDelegateField;

		// Token: 0x0400009B RID: 155
		private static readonly Native.YGNodeStyleGetOverflowDelegate YGNodeStyleGetOverflowDelegateField;

		// Token: 0x0400009C RID: 156
		private static readonly Native.YGNodeStyleGetDisplayDelegate YGNodeStyleGetDisplayDelegateField;

		// Token: 0x0400009D RID: 157
		private static readonly Native.YGNodeStyleGetFlexGrowDelegate YGNodeStyleGetFlexGrowDelegateField;

		// Token: 0x0400009E RID: 158
		private static readonly Native.YGNodeStyleGetFlexShrinkDelegate YGNodeStyleGetFlexShrinkDelegateField;

		// Token: 0x0400009F RID: 159
		private static readonly Native.YGNodeGetComputedFlexBasisDelegate YGNodeGetComputedFlexBasisDelegateField;

		// Token: 0x040000A0 RID: 160
		private static readonly Native.YGNodeStyleSetAspectRatioDelegate YGNodeStyleSetAspectRatioDelegateField;

		// Token: 0x040000A1 RID: 161
		private static readonly Native.YGNodeStyleGetAspectRatioDelegate YGNodeStyleGetAspectRatioDelegateField;

		// Token: 0x040000A2 RID: 162
		private static readonly Native.YGNodeStyleGetBorderDelegate YGNodeStyleGetBorderDelegateField;

		// Token: 0x040000A3 RID: 163
		private static readonly Native.YGNodeLayoutGetDirectionDelegate YGNodeLayoutGetDirectionDelegateField;

		// Token: 0x040000A4 RID: 164
		private static readonly Native.YGNodeStyleGetFlexBasis_InjectedDelegate YGNodeStyleGetFlexBasis_InjectedDelegateField;

		// Token: 0x040000A5 RID: 165
		private static readonly Native.YGNodeStyleGetWidth_InjectedDelegate YGNodeStyleGetWidth_InjectedDelegateField;

		// Token: 0x040000A6 RID: 166
		private static readonly Native.YGNodeStyleGetHeight_InjectedDelegate YGNodeStyleGetHeight_InjectedDelegateField;

		// Token: 0x040000A7 RID: 167
		private static readonly Native.YGNodeStyleGetMinWidth_InjectedDelegate YGNodeStyleGetMinWidth_InjectedDelegateField;

		// Token: 0x040000A8 RID: 168
		private static readonly Native.YGNodeStyleGetMinHeight_InjectedDelegate YGNodeStyleGetMinHeight_InjectedDelegateField;

		// Token: 0x040000A9 RID: 169
		private static readonly Native.YGNodeStyleGetMaxWidth_InjectedDelegate YGNodeStyleGetMaxWidth_InjectedDelegateField;

		// Token: 0x040000AA RID: 170
		private static readonly Native.YGNodeStyleGetMaxHeight_InjectedDelegate YGNodeStyleGetMaxHeight_InjectedDelegateField;

		// Token: 0x040000AB RID: 171
		private static readonly Native.YGNodeStyleGetPosition_InjectedDelegate YGNodeStyleGetPosition_InjectedDelegateField;

		// Token: 0x040000AC RID: 172
		private static readonly Native.YGNodeStyleGetMargin_InjectedDelegate YGNodeStyleGetMargin_InjectedDelegateField;

		// Token: 0x040000AD RID: 173
		private static readonly Native.YGNodeStyleGetPadding_InjectedDelegate YGNodeStyleGetPadding_InjectedDelegateField;

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x060000AB RID: 171
		private delegate IntPtr YGNodeNewDelegate();

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x060000AD RID: 173
		private delegate void YGNodeResetDelegate(IntPtr node);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x060000AF RID: 175
		private delegate int YGNodeGetInstanceCountDelegate();

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x060000B1 RID: 177
		private delegate int YGConfigGetInstanceCountDelegate();

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000B3 RID: 179
		private delegate void YGConfigSetExperimentalFeatureEnabledDelegate(IntPtr config, YogaExperimentalFeature feature, bool enabled);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x060000B5 RID: 181
		private delegate bool YGConfigIsExperimentalFeatureEnabledDelegate(IntPtr config, YogaExperimentalFeature feature);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x060000B7 RID: 183
		private delegate float YGConfigGetPointScaleFactorDelegate(IntPtr config);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x060000B9 RID: 185
		private delegate void YGNodePrintDelegate(IntPtr node, YogaPrintOptions options);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060000BB RID: 187
		private delegate void YGNodeSetBaselineFuncDelegate(IntPtr node);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000BD RID: 189
		private delegate void YGNodeRemoveBaselineFuncDelegate(IntPtr node);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000BF RID: 191
		private delegate void YGNodeStyleSetDirectionDelegate(IntPtr node, YogaDirection direction);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000C1 RID: 193
		private delegate YogaFlexDirection YGNodeStyleGetFlexDirectionDelegate(IntPtr node);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060000C3 RID: 195
		private delegate YogaJustify YGNodeStyleGetJustifyContentDelegate(IntPtr node);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000C5 RID: 197
		private delegate YogaAlign YGNodeStyleGetAlignContentDelegate(IntPtr node);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000C7 RID: 199
		private delegate YogaAlign YGNodeStyleGetAlignItemsDelegate(IntPtr node);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000C9 RID: 201
		private delegate YogaAlign YGNodeStyleGetAlignSelfDelegate(IntPtr node);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000CB RID: 203
		private delegate YogaPositionType YGNodeStyleGetPositionTypeDelegate(IntPtr node);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000CD RID: 205
		private delegate YogaWrap YGNodeStyleGetFlexWrapDelegate(IntPtr node);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000CF RID: 207
		private delegate YogaOverflow YGNodeStyleGetOverflowDelegate(IntPtr node);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000D1 RID: 209
		private delegate YogaDisplay YGNodeStyleGetDisplayDelegate(IntPtr node);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000D3 RID: 211
		private delegate float YGNodeStyleGetFlexGrowDelegate(IntPtr node);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000D5 RID: 213
		private delegate float YGNodeStyleGetFlexShrinkDelegate(IntPtr node);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000D7 RID: 215
		private delegate float YGNodeGetComputedFlexBasisDelegate(IntPtr node);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000D9 RID: 217
		private delegate void YGNodeStyleSetAspectRatioDelegate(IntPtr node, float aspectRatio);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000DB RID: 219
		private delegate float YGNodeStyleGetAspectRatioDelegate(IntPtr node);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000DD RID: 221
		private delegate float YGNodeStyleGetBorderDelegate(IntPtr node, YogaEdge edge);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060000DF RID: 223
		private delegate YogaDirection YGNodeLayoutGetDirectionDelegate(IntPtr node);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000E1 RID: 225
		private delegate void YGNodeStyleGetFlexBasis_InjectedDelegate(IntPtr node, [Out] IntPtr ret);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000E3 RID: 227
		private delegate void YGNodeStyleGetWidth_InjectedDelegate(IntPtr node, [Out] IntPtr ret);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000E5 RID: 229
		private delegate void YGNodeStyleGetHeight_InjectedDelegate(IntPtr node, [Out] IntPtr ret);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060000E7 RID: 231
		private delegate void YGNodeStyleGetMinWidth_InjectedDelegate(IntPtr node, [Out] IntPtr ret);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000E9 RID: 233
		private delegate void YGNodeStyleGetMinHeight_InjectedDelegate(IntPtr node, [Out] IntPtr ret);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000EB RID: 235
		private delegate void YGNodeStyleGetMaxWidth_InjectedDelegate(IntPtr node, [Out] IntPtr ret);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060000ED RID: 237
		private delegate void YGNodeStyleGetMaxHeight_InjectedDelegate(IntPtr node, [Out] IntPtr ret);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x060000EF RID: 239
		private delegate void YGNodeStyleGetPosition_InjectedDelegate(IntPtr node, YogaEdge edge, [Out] IntPtr ret);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x060000F1 RID: 241
		private delegate void YGNodeStyleGetMargin_InjectedDelegate(IntPtr node, YogaEdge edge, [Out] IntPtr ret);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x060000F3 RID: 243
		private delegate void YGNodeStyleGetPadding_InjectedDelegate(IntPtr node, YogaEdge edge, [Out] IntPtr ret);
	}
}
